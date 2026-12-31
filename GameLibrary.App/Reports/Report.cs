using System.Globalization;
using System.Text;
using GameLibrary.App.Algorithms;
using GameLibrary.App.Models;

namespace GameLibrary.App.Reports;

/// <summary>Common report logic; subclasses only say what to rank by.</summary>
public abstract class Report
{
    public abstract string Title { get; }
    protected abstract int Compare(Player a, Player b);

    public List<Player> Generate(IEnumerable<Player> players, ISortStrategy<Player> sorter, int top = 10)
    {
        // Ties are broken by ID so both sort strategies give the same order.
        Comparison<Player> comparison = (a, b) =>
        {
            int result = Compare(a, b);
            return result != 0 ? result : a.Id.CompareTo(b.Id);
        };
        return sorter.Sort(players, comparison).Take(top).ToList();
    }

    public static void ExportCsv(string path, IEnumerable<Player> players)
    {
        var csv = new StringBuilder("Rank,Id,Username,Type,TotalHours,TopScore,Rating\n");
        int rank = 1;
        foreach (Player p in players)
        {
            csv.AppendLine(string.Join(",",
                rank++, p.Id, Escape(p.Username), p.Category,
                p.TotalHours.ToString("F1", CultureInfo.InvariantCulture), p.TopScore,
                p.CalculateRating().ToString("F1", CultureInfo.InvariantCulture)));
        }
        File.WriteAllText(path, csv.ToString());
    }

    // Quotes special characters and stops spreadsheets reading text as a formula.
    private static string Escape(string value)
    {
        if (value.Length > 0 && "=+-@".Contains(value[0])) value = "'" + value;
        return $"\"{value.Replace("\"", "\"\"")}\"";
    }
}
