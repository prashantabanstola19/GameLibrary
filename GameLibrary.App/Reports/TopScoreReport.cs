using GameLibrary.App.Models;

namespace GameLibrary.App.Reports;

public class TopScoreReport : Report
{
    public override string Title => "Top Scores";
    protected override int Compare(Player a, Player b) => b.TopScore.CompareTo(a.TopScore);
}
