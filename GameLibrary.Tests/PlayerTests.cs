using GameLibrary.App.Algorithms;
using GameLibrary.App.Data;
using GameLibrary.App.Logging;
using GameLibrary.App.Models;
using GameLibrary.App.Reports;
using GameLibrary.App.Services;
using Xunit;

namespace GameLibrary.Tests;

public class PlayerTests : IDisposable
{
    private sealed class FakeLogger : ILogger
    {
        public List<string> Messages { get; } = new();
        public void Log(string message) => Messages.Add(message);
    }

    private readonly string _folder = Directory.CreateTempSubdirectory().FullName;
    private readonly FakeLogger _logger = new();

    private string DataFile => Path.Combine(_folder, "players.json");

    private PlayerService NewService() =>
        new(new PlayerRepository(), new JsonPlayerStore(DataFile, _logger), _logger);

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Fact]
    public void AddPlayer_DuplicateId_Throws()
    {
        var service = NewService();
        service.AddPlayer(PlayerType.Casual, 1, "alpha");
        Assert.Throws<InvalidOperationException>(() => service.AddPlayer(PlayerType.Casual, 1, "bravo"));
    }

    [Fact]
    public void AddPlayer_DuplicateUsernameDifferentCase_Throws()
    {
        var service = NewService();
        service.AddPlayer(PlayerType.Casual, 1, "alpha");
        Assert.Throws<InvalidOperationException>(() => service.AddPlayer(PlayerType.Casual, 2, "ALPHA"));
    }

    [Fact]
    public void RecordSession_AddsHoursAndKeepsBestScore()
    {
        var player = PlayerFactory.Create(PlayerType.Casual, 1, "alpha");
        player.RecordSession("Chess", 2, 500);
        player.RecordSession("chess", 3, 100);
        Assert.Equal(5, player.TotalHours);
        Assert.Equal(500, player.TopScore);
        Assert.Single(player.Games);
    }

    [Fact]
    public void RecordSession_NegativeHours_Throws()
    {
        var player = PlayerFactory.Create(PlayerType.Casual, 1, "alpha");
        Assert.Throws<ArgumentOutOfRangeException>(() => player.RecordSession("Chess", -1, 10));
    }

    [Fact]
    public void FindById_UnorderedInserts_FindsCorrectPlayer()
    {
        var service = NewService();
        service.AddPlayer(PlayerType.Casual, 30, "charlie");
        service.AddPlayer(PlayerType.Casual, 10, "alpha");
        service.AddPlayer(PlayerType.Casual, 20, "bravo");
        Assert.Equal("bravo", service.FindById(20)?.Username);
        Assert.Null(service.FindById(25));
    }

    [Fact]
    public void FindByUsername_PartialIgnoringCase_ReturnsMatch()
    {
        var service = NewService();
        service.AddPlayer(PlayerType.Casual, 1, "NovaStrike");
        Assert.Single(service.FindByUsername("strik"));
    }

    [Fact]
    public void MergeSortAndBuiltInSort_GiveSameResult()
    {
        int[] numbers = { 5, 1, 9, 1, 3 };
        Comparison<int> ascending = (a, b) => a.CompareTo(b);
        var manual = new MergeSortStrategy<int>().Sort(numbers, ascending);
        var builtIn = new BuiltInSortStrategy<int>().Sort(numbers, ascending);
        Assert.Equal(new[] { 1, 1, 3, 5, 9 }, manual);
        Assert.Equal(manual, builtIn);
    }

    [Fact]
    public void TopScoreReport_OrdersHighestFirst()
    {
        var low = PlayerFactory.Create(PlayerType.Casual, 1, "low");
        var high = PlayerFactory.Create(PlayerType.Competitive, 2, "high");
        low.RecordSession("Chess", 1, 10);
        high.RecordSession("Chess", 1, 99);
        var result = new TopScoreReport().Generate(new[] { low, high }, new MergeSortStrategy<Player>());
        Assert.Equal("high", result[0].Username);
    }

    [Fact]
    public void SaveThenLoad_KeepsSubclassAndStats()
    {
        var first = NewService();
        first.AddPlayer(PlayerType.Competitive, 7, "alpha");
        first.RecordSession(7, "Chess", 4, 250);

        var second = NewService();
        second.Load();
        Player loaded = Assert.IsType<CompetitivePlayer>(second.FindById(7));
        Assert.Equal(250, loaded.TopScore);
    }

    [Fact]
    public void Load_MalformedFile_ReturnsEmptyAndKeepsBackup()
    {
        File.WriteAllText(DataFile, "{ this is not json");
        var service = NewService();
        service.Load();
        Assert.Empty(service.Players);
        Assert.Single(Directory.GetFiles(_folder, "*.bad"));
    }
}
