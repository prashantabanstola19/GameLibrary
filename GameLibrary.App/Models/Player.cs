using System.Text.Json.Serialization;

namespace GameLibrary.App.Models;

/// <summary>Base class for every player. JSON stores a "type" field so the right subclass is loaded.</summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(CasualPlayer), "casual")]
[JsonDerivedType(typeof(CompetitivePlayer), "competitive")]
public abstract class Player : IEntity
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public List<GameStat> Games { get; set; } = new();

    [JsonIgnore] public double TotalHours => Games.Sum(g => g.HoursPlayed);
    [JsonIgnore] public int TopScore => Games.Count == 0 ? 0 : Games.Max(g => g.HighScore);
    [JsonIgnore] public abstract string Category { get; }

    /// <summary>Rating used by the leaderboard. Each player type calculates it differently.</summary>
    public abstract double CalculateRating();

    /// <summary>Adds a play session: hours accumulate, the high score only ever goes up.</summary>
    public void RecordSession(string gameName, double hours, int score)
    {
        if (string.IsNullOrWhiteSpace(gameName))
            throw new ArgumentException("Game name cannot be empty.");
        if (!double.IsFinite(hours) || hours < 0 || hours > 24)
            throw new ArgumentOutOfRangeException(nameof(hours), "Session hours must be between 0 and 24.");
        if (score < 0)
            throw new ArgumentOutOfRangeException(nameof(score), "Score cannot be negative.");

        GameStat? stat = FindGame(gameName);
        if (stat == null)
        {
            stat = new GameStat { GameName = gameName.Trim() };
            Games.Add(stat);
        }
        stat.HoursPlayed += hours;
        stat.HighScore = Math.Max(stat.HighScore, score);
    }

    public GameStat? FindGame(string gameName) =>
        Games.FirstOrDefault(g => g.GameName.Equals(gameName.Trim(), StringComparison.OrdinalIgnoreCase));

    public override string ToString() =>
        $"{Id,-6}{Username,-18}{Category,-13}{TotalHours,8:F1}{TopScore,11}{CalculateRating(),10:F1}";
}
