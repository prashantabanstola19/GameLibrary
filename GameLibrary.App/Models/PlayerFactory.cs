namespace GameLibrary.App.Models;

public enum PlayerType { Casual = 1, Competitive = 2 }

/// <summary>Factory pattern: the only place that decides which subclass to create.</summary>
public static class PlayerFactory
{
    public static Player Create(PlayerType type, int id, string username)
    {
        Player player = type switch
        {
            PlayerType.Casual => new CasualPlayer(),
            PlayerType.Competitive => new CompetitivePlayer(),
            _ => throw new ArgumentOutOfRangeException(nameof(type), "Unknown player type.")
        };
        player.Id = id;
        player.Username = username;
        return player;
    }
}
