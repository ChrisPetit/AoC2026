using System.Text;
using Spectre.Console;

namespace Runner.Viz;

/// <summary>How often each container ID occurs, which three are picked, and whether ties make the pick arbitrary.</summary>
public sealed class Day01Visualization : IVisualization
{
    public int Day => 1;

    public string Describe(int part) => part == 1
        ? "how often each ID occurs; the three most common are multiplied"
        : "how often each ID occurs; the three least common are multiplied";

    public void Show(int part, string[] input, InputKind kind)
    {
        var ids = input.Where(l => !string.IsNullOrWhiteSpace(l)).Select(l => long.Parse(l.Trim())).ToList();
        var tally = ids.CountBy(id => id).ToList(); // first-seen order, same as the solution
        var ranked = (part == 1 ? tally.OrderByDescending(p => p.Value) : tally.OrderBy(p => p.Value)).ToList();
        var picked = ranked.Take(3).Select(p => p.Key).ToHashSet();
        var counts = tally.ToDictionary(p => p.Key, p => p.Value);
        var maxCount = tally.Max(p => p.Value);
        long min = ids.Min(), max = ids.Max();

        AnsiConsole.MarkupLine($"{ids.Count} IDs read, {tally.Count} distinct, ranging {min}…{max}.\n");

        // Every possible ID in the range as one cell, coloured by how often it occurs.
        var width = (int)Math.Min(max - min + 1, Math.Max(10, (AnsiConsole.Profile.Width - 12) / 10 * 10));
        var start = min - min % 10;
        var sb = new StringBuilder();
        for (var row = start; row <= max; row += width)
        {
            sb.Append($"[grey]{row,7}[/]  ");
            for (var id = row; id < row + width && id <= max; id++)
            {
                if (id < min) sb.Append(' ');
                else if (picked.Contains(id)) sb.Append("[bold magenta]◆[/]");
                else if (counts.TryGetValue(id, out var c)) sb.Append(Palette.Paint(Palette.Heat(c / (double)maxCount), "█"));
                else sb.Append("[grey15]·[/]");
            }

            sb.Append('\n');
        }

        AnsiConsole.Write(new Panel(new Markup(sb.ToString().TrimEnd())).Header("every ID in the range, one cell each").Border(BoxBorder.Rounded));
        AnsiConsole.MarkupLine($"[grey15]·[/] never  {Palette.HeatLegend("1×", $"{maxCount}×")}  [bold magenta]◆[/] picked\n");

        var chart = new BarChart().Width(60).Label("How many IDs occur this many times");
        foreach (var group in tally.GroupBy(p => p.Value).OrderBy(g => g.Key))
            chart.AddItem($"{group.Key}×", group.Count(), Palette.Heat(group.Key / (double)maxCount));
        AnsiConsole.Write(chart);

        var table = new Table().Border(TableBorder.Rounded).Title(part == 1 ? "most common" : "least common")
            .AddColumn("Rank").AddColumn(new TableColumn("ID").RightAligned()).AddColumn(new TableColumn("Count").RightAligned());
        for (var i = 0; i < Math.Min(6, ranked.Count); i++)
        {
            var style = i < 3 ? "bold magenta" : "grey";
            table.AddRow($"[{style}]{i + 1}[/]", $"[{style}]{ranked[i].Key}[/]", $"[{style}]{ranked[i].Value}[/]");
        }

        AnsiConsole.Write(table);

        if (ranked.Count > 3 && ranked[2].Value == ranked[3].Value)
        {
            var tied = ranked.Count(p => p.Value == ranked[2].Value);
            AnsiConsole.MarkupLine($"[yellow]⚠ {tied} IDs occur {ranked[2].Value}× at the cut-off.[/] The sort is stable, so the solution keeps the ones that appear first in the input.");
        }

        var product = ranked.Take(3).Aggregate(1L, (a, p) => a * p.Key);
        AnsiConsole.MarkupLine($"\n{string.Join(" × ", ranked.Take(3).Select(p => p.Key))} = [bold green]{product}[/]");
    }
}
