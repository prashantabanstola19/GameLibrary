using GameLibrary.App.Models;

namespace GameLibrary.App.Reports;

public class RatingReport : Report
{
    public override string Title => "Overall Rating";
    protected override int Compare(Player a, Player b) => b.CalculateRating().CompareTo(a.CalculateRating());
}
