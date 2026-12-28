namespace GameLibrary.App.Models;

/// <summary>A player's statistics for one game.</summary>
public class GameStat
{
    public string GameName { get; set; } = "";
    public double HoursPlayed { get; set; }
    public int HighScore { get; set; }
}
