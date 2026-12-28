namespace GameLibrary.App.Models;

/// <summary>Casual players are rated mostly on time spent playing.</summary>
public class CasualPlayer : Player
{
    public override string Category => "Casual";
    public override double CalculateRating() => TotalHours * 10 + TopScore * 0.01;
}
