using System.Text.Json;
using GameLibrary.App.Logging;
using GameLibrary.App.Models;

namespace GameLibrary.App.Data;

/// <summary>Saves and loads players as JSON, coping with missing and damaged files.</summary>
public class JsonPlayerStore : IPlayerStore
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        AllowOutOfOrderMetadataProperties = true // "type" may appear anywhere if the file is hand-edited
    };

    private readonly string _path;
    private readonly ILogger _logger;

    public JsonPlayerStore(string path, ILogger logger)
    {
        _path = path;
        _logger = logger;
    }

    public List<Player> Load()
    {
        if (!File.Exists(_path))
        {
            _logger.Log("No data file found. Starting with an empty library.");
            return new List<Player>();
        }

        try
        {
            var players = JsonSerializer.Deserialize<List<Player>>(File.ReadAllText(_path), Options);
            if (players == null || players.Any(p => !IsValid(p)))
                throw new JsonException("The file contains missing or invalid player records.");
            if (players.Select(p => p.Id).Distinct().Count() != players.Count)
                throw new JsonException("The file contains duplicate player IDs.");

            _logger.Log($"Loaded {players.Count} player(s).");
            return players;
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
            // Keep a copy of the damaged file so the next save does not destroy it.
            string backup = $"{_path}.{DateTime.Now:yyyyMMdd_HHmmss}.bad";
            File.Copy(_path, backup, overwrite: true);
            _logger.Log($"ERROR: malformed data file ({ex.Message}). Backed up to {backup}.");
            return new List<Player>();
        }
    }

    public void Save(IEnumerable<Player> players)
    {
        // Write to a temporary file first so a crash cannot leave a half-written data file.
        string temporary = _path + ".tmp";
        File.WriteAllText(temporary, JsonSerializer.Serialize(players.ToList(), Options));
        File.Move(temporary, _path, overwrite: true);
    }

    private static bool IsValid(Player? p) =>
        p != null && p.Id > 0 && !string.IsNullOrWhiteSpace(p.Username) && p.Games != null &&
        p.Games.All(g => g != null && !string.IsNullOrWhiteSpace(g.GameName) &&
                         g.HoursPlayed >= 0 && g.HighScore >= 0);
}
