using System.Text.RegularExpressions;
using GameLibrary.App.Algorithms;
using GameLibrary.App.Data;
using GameLibrary.App.Logging;
using GameLibrary.App.Models;

namespace GameLibrary.App.Services;

/// <summary>Business rules. Every successful change is saved and logged.</summary>
public class PlayerService
{
    private readonly IRepository<Player> _repository;
    private readonly IPlayerStore _store;
    private readonly ILogger _logger;

    public PlayerService(IRepository<Player> repository, IPlayerStore store, ILogger logger)
    {
        _repository = repository;
        _store = store;
        _logger = logger;
    }

    public IReadOnlyList<Player> Players => _repository.GetAll();

    public void Load()
    {
        foreach (Player player in _store.Load())
            _repository.Add(player);
    }

    public void Save() => _store.Save(_repository.GetAll());

    public Player AddPlayer(PlayerType type, int id, string username)
    {
        if (id <= 0) throw new ArgumentException("ID must be a positive number.");
        username = ValidateUsername(username);

        Player player = PlayerFactory.Create(type, id, username);
        _repository.Add(player);
        Commit($"Added {player.Category} player {id} '{username}'.");
        return player;
    }

    public void RenamePlayer(int id, string newUsername)
    {
        Player player = GetRequired(id);
        newUsername = ValidateUsername(newUsername, id);
        string oldName = player.Username;
        player.Username = newUsername;
        Commit($"Renamed player {id} from '{oldName}' to '{newUsername}'.");
    }

    public void RecordSession(int id, string game, double hours, int score)
    {
        GetRequired(id).RecordSession(game, hours, score);
        Commit($"Recorded session for player {id}: {game.Trim()}, {hours} h, score {score}.");
    }

    /// <summary>Overwrites totals, to correct a mistake.</summary>
    public void CorrectStats(int id, string game, double totalHours, int highScore)
    {
        GameStat stat = GetRequired(id).FindGame(game)
            ?? throw new KeyNotFoundException($"That player has no record for '{game}'.");
        if (!double.IsFinite(totalHours) || totalHours < 0 || highScore < 0)
            throw new ArgumentException("Hours and score cannot be negative.");

        stat.HoursPlayed = totalHours;
        stat.HighScore = highScore;
        Commit($"Corrected {stat.GameName} for player {id}: {totalHours} h, score {highScore}.");
    }

    public void RemovePlayer(int id)
    {
        if (!_repository.Remove(id))
            throw new KeyNotFoundException($"No player with ID {id}.");
        Commit($"Removed player {id}.");
    }

    public Player? FindById(int id) => _repository.GetById(id);

    public List<Player> FindByUsername(string text) =>
        SearchAlgorithms.LinearSearchByUsername(_repository.GetAll(), text.Trim());

    private Player GetRequired(int id) =>
        _repository.GetById(id) ?? throw new KeyNotFoundException($"No player with ID {id}.");

    private string ValidateUsername(string username, int? ownId = null)
    {
        username = username.Trim();
        if (!Regex.IsMatch(username, "^[A-Za-z0-9_]{3,16}$"))
            throw new ArgumentException("Username must be 3-16 letters, digits or underscores.");

        if (_repository.GetAll().Any(p => p.Id != ownId &&
                p.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"Username '{username}' is already taken.");
        return username;
    }

    private void Commit(string message)
    {
        Save();
        _logger.Log(message);
    }
}
