using GameLibrary.App.Models;

namespace GameLibrary.App.Reports;

public class MostActiveReport : Report
{
    public override string Title => "Most Active Players";
    protected override int Compare(Player a, Player b) => b.TotalHours.CompareTo(a.TotalHours);
}
