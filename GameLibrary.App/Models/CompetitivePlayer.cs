namespace GameLibrary.App.Models;

/// <summary>Competitive players are rated mostly on their best score.</summary>
public class CompetitivePlayer : Player
{
    public override string Category => "Competitive";
    public override double CalculateRating() => TopScore * 0.1 + TotalHours;
}
