using System.Numerics;
using System.Text.RegularExpressions;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Runner.Viz;

/// <summary>
/// Part 1: the search press by press, showing how many presses only revisit values and one way to
/// reach each new value. Part 2: every value 0–9999 as a 100×100 map, filled in by fewest presses.
/// </summary>
public sealed partial class Day05Visualization : IVisualization
{
    public int Day => 5;

    public string Describe(int part) => part == 1
        ? "values reachable press by press, with one way to reach each"
        : "map of the values 0–9999, filled in by fewest presses";

    public void Show(int part, string[] input, InputKind kind)
    {
        var labels = input.SelectMany(l => ButtonRegex().Matches(l)).Select(m => m.Value).ToArray();
        var buttons = Day05.Puzzle01.ParseButtons(input);
        AnsiConsole.MarkupLine($"Buttons: [bold]{Markup.Escape(string.Join("  ", labels))}[/]\n");

        if (part == 1) ShowPart1(labels, buttons);
        else ShowPart2(labels, buttons);
    }

    private static void ShowPart1(string[] labels, List<Func<BigInteger, BigInteger>> buttons)
    {
        var path = new Dictionary<BigInteger, string> { [0] = "" };
        var frontier = new List<BigInteger> { 0 };
        var table = new Table().Border(TableBorder.Rounded)
            .AddColumn("Presses").AddColumn(new TableColumn("Tried").RightAligned())
            .AddColumn(new TableColumn("New").RightAligned()).AddColumn(new TableColumn("Repeats").RightAligned())
            .AddColumn("New values (one way to reach each)");
        table.AddRow("0", "", "1", "", "0  [grey](start)[/]");

        AnsiConsole.MarkupLine("Each round presses every button on every value that was new in the round before.");
        AnsiConsole.MarkupLine("[grey]Repeats are presses that land on a value already found; they add nothing to the sum.[/]\n");
        AnsiConsole.Live(table).Start(ctx =>
        {
            ctx.Refresh();
            for (var press = 1; press <= 3; press++)
            {
                Pace.Wait(900);
                var next = new List<BigInteger>();
                var tried = 0;
                foreach (var value in frontier)
                    for (var i = 0; i < buttons.Count; i++)
                    {
                        tried++;
                        var result = buttons[i](value);
                        if (path.TryAdd(result, path[value] + labels[i])) next.Add(result);
                    }

                table.AddRow($"{press}", $"{tried}", $"{next.Count}", $"[grey]{tried - next.Count}[/]", Sample(next, path));
                frontier = next;
                ctx.Refresh();
            }
        });

        var sum = path.Keys.Aggregate(BigInteger.Zero, (a, b) => a + b);
        AnsiConsole.MarkupLine($"\n{path.Count} distinct values, sum [bold green]{sum}[/]");
    }

    private static string Sample(List<BigInteger> values, Dictionary<BigInteger, string> path)
    {
        var sorted = values.Order().ToList();
        var show = sorted.Count <= 20 ? sorted.Count : 8;
        var lines = sorted.Take(show).Select(v => $"{v}  [grey]{Markup.Escape(path[v])}[/]").ToList();
        if (sorted.Count > show) lines.Add($"[grey]… and {sorted.Count - show} more, up to {sorted[^1]}[/]");
        return lines.Count == 0 ? "[grey](none)[/]" : string.Join("\n", lines);
    }

    private static void ShowPart2(string[] labels, List<Func<BigInteger, BigInteger>> buttons)
    {
        const int max = 9999;
        var depth = Enumerable.Repeat(-1, max + 1).ToArray();
        var parent = new (int From, int Button)[max + 1];
        depth[0] = 0;
        var queue = new Queue<int>([0]);
        while (queue.TryDequeue(out var value))
            for (var i = 0; i < buttons.Count; i++)
            {
                var result = buttons[i](value);
                if (result > max || depth[(int)result] >= 0) continue;
                depth[(int)result] = depth[value] + 1;
                parent[(int)result] = (value, i);
                queue.Enqueue((int)result);
            }

        var maxDepth = depth.Max();
        // Full resolution needs ~50 text rows for the map; otherwise each dot covers 2×2 values.
        var scale = AnsiConsole.Profile.Height >= 62 && AnsiConsole.Profile.Width >= 110 ? 1 : 2;

        AnsiConsole.MarkupLine("Breadth-first search: every button on every value, ignoring presses that would go past 9999.");
        AnsiConsole.MarkupLine($"[grey]Map: row = value / 100, column = value % 100{(scale == 2 ? "; each dot is a 2×2 block of values (dimmer = fewer of them reachable)" : "")}.[/]");
        AnsiConsole.MarkupLine(Pace.SkipHint + "\n");

        AnsiConsole.Live(Frame(depth, 0, maxDepth, scale)).Start(ctx =>
        {
            for (var d = 0; d <= maxDepth; d++)
            {
                ctx.UpdateTarget(Frame(depth, d, maxDepth, scale));
                Pace.Wait(d < 6 ? 700 : 250);
            }
        });

        var chart = new BarChart().Width(60).Label("New values per number of presses");
        for (var d = 0; d <= maxDepth; d++)
            chart.AddItem($"{d}", depth.Count(x => x == d), Palette.Heat(maxDepth == 0 ? 1 : d / (double)maxDepth));
        AnsiConsole.Write(chart);

        var deepest = Array.LastIndexOf(depth, maxDepth);
        var route = new List<string>();
        for (var v = deepest; v != 0; v = parent[v].From) route.Add(labels[parent[v].Button]);
        route.Reverse();

        var reachable = depth.Count(x => x >= 0);
        var sum = Enumerable.Range(0, max + 1).Where(v => depth[v] >= 0).Sum(v => (long)v);
        AnsiConsole.MarkupLine($"\nHardest to reach: [bold]{deepest}[/] needs {maxDepth} presses: [grey]{Markup.Escape(string.Concat(route))}[/]");
        AnsiConsole.MarkupLine($"{reachable} of 10000 values reachable, sum [bold green]{sum}[/]");
    }

    private static IRenderable Frame(int[] depth, int upTo, int maxDepth, int scale)
    {
        var size = 100 / scale;
        var pixels = new Color?[size, size];
        for (var py = 0; py < size; py++)
        for (var px = 0; px < size; px++)
        {
            var best = int.MaxValue;
            var hits = 0;
            for (var dy = 0; dy < scale; dy++)
            for (var dx = 0; dx < scale; dx++)
            {
                var d = depth[(py * scale + dy) * 100 + px * scale + dx];
                if (d < 0 || d > upTo) continue;
                hits++;
                best = Math.Min(best, d);
            }

            if (hits == 0) continue;
            var color = Palette.Heat(maxDepth == 0 ? 1 : best / (double)maxDepth);
            pixels[px, py] = scale == 1 ? color : Palette.Lerp(Palette.Faint, color, 0.35 + 0.65 * hits / (scale * scale));
        }

        var axis = string.Join("\n", Enumerable.Range(0, (size + 1) / 2)
            .Select(line => line % 5 == 0 ? $"[grey]{line * 2 * scale * 100,5}[/]" : ""));
        var grid = new Grid().AddColumn(new GridColumn().PadRight(1)).AddColumn();
        grid.AddRow(new Markup(axis), Pixels.Render(pixels));

        var reached = depth.Count(d => d >= 0 && d <= upTo);
        return new Rows(
            grid,
            new Markup($"\n{Palette.HeatLegend("0 presses", $"{maxDepth}")}"),
            new Markup($"[bold]≤ {upTo} presses:[/] {reached} values reachable"));
    }

    [GeneratedRegex(@"\[[^\]]+\]")]
    private static partial Regex ButtonRegex();
}
