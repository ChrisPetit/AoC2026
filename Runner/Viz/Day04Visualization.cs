using System.Text;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Runner.Viz;

/// <summary>
/// Barcodes folded into rows of length p: p works when every column agrees on one colour. Shows why
/// each shorter p fails (the first clash), the fold that works, and the instruction list it gives.
/// </summary>
public sealed class Day04Visualization : IVisualization
{
    public int Day => 4;

    public string Describe(int part) => part == 1
        ? "each barcode folded into rows; the shortest fold where every column agrees"
        : "the whole input as one barcode, folded the same way";

    public void Show(int part, string[] input, InputKind kind)
    {
        AnsiConsole.MarkupLine("An instruction list of length p prints position i with instruction i mod p.");
        AnsiConsole.MarkupLine("Fold the barcode into rows of p: p works when no column holds two different colours ([grey]·[/] = unknown, fits anything).\n");

        if (part == 1)
        {
            var barcodes = input.Where(l => l.Length > 0).ToList();
            var shown = kind == InputKind.Example ? barcodes.Count : Math.Min(5, barcodes.Count);
            foreach (var barcode in barcodes.Take(shown))
                AnsiConsole.Write(Explain(barcode, maxRows: 12));
            if (shown < barcodes.Count) AnsiConsole.MarkupLine($"[grey]… {barcodes.Count - shown} more barcodes not drawn.[/]\n");

            var periods = barcodes.Select(Day04.Puzzle01.ShortestPeriod).ToList();
            var chart = new BarChart().Width(60).Label("shortest instruction list length, over all barcodes");
            foreach (var g in periods.GroupBy(p => p).OrderBy(g => g.Key).Take(20))
                chart.AddItem($"{g.Key}", g.Count(), Palette.Heat(g.Key / (double)periods.Max()));
            AnsiConsole.Write(chart);
            AnsiConsole.MarkupLine($"\nSum over {barcodes.Count} barcodes: [bold green]{periods.Sum(p => (long)p)}[/]");
        }
        else
        {
            var joined = string.Concat(input);
            AnsiConsole.Write(Explain(joined, maxRows: 14));
            AnsiConsole.MarkupLine($"Shortest list for the joined barcode: [bold green]{Day04.Puzzle01.ShortestPeriod(joined)}[/]");
        }
    }

    private static IRenderable Explain(string barcode, int maxRows)
    {
        var p = Day04.Puzzle01.ShortestPeriod(barcode);
        var width = Math.Max(10, AnsiConsole.Profile.Width - 12);
        var lines = new List<string>();

        lines.Add($"{Cells(barcode, width)}  [grey]{barcode.Length} positions[/]");
        const int maxRejected = 6;
        for (var q = 1; q < p && q <= maxRejected; q++)
        {
            var (a, b) = FirstClash(barcode, q)!.Value;
            lines.Add($"[red]p = {q} ✗[/] positions {a} and {b} share column {a % q} but are {Cell(barcode[a])} vs {Cell(barcode[b])}");
        }

        if (p - 1 > maxRejected) lines.Add($"[grey]… p = {maxRejected + 1} to {p - 1} fail the same way[/]");
        lines.Add($"[green]p = {p} ✓[/] every column agrees:");

        var rows = (barcode.Length + p - 1) / p;
        for (var r = 0; r < Math.Min(rows, maxRows); r++)
            lines.Add("   " + Cells(barcode.Substring(r * p, Math.Min(p, barcode.Length - r * p)), width));
        if (rows > maxRows) lines.Add($"   [grey]… {rows - maxRows} more rows[/]");

        var instructions = new string(Enumerable.Range(0, p)
            .Select(col => Enumerable.Range(0, rows).Select(r => r * p + col).Where(i => i < barcode.Length)
                .Select(i => barcode[i]).FirstOrDefault(c => c != '?', '?'))
            .ToArray());
        lines.Add("   " + new string('─', Math.Min(p, width)));
        lines.Add("   " + Cells(instructions, width) + "  [grey]instruction list (· = any colour)[/]");

        return new Panel(new Markup(string.Join("\n", lines))).Header($"shortest list: {p}").Border(BoxBorder.Rounded);
    }

    private static (int, int)? FirstClash(string s, int p)
    {
        for (var r = 0; r < p; r++)
        {
            var first = -1;
            for (var i = r; i < s.Length; i += p)
            {
                if (s[i] == '?') continue;
                if (first < 0) first = i;
                else if (s[i] != s[first]) return (first, i);
            }
        }

        return null;
    }

    private static string Cell(char c) => c == '?' ? "[grey35]·[/]" : Palette.Paint(Palette.Rainbow(c), "■");

    private static string Cells(string s, int width)
    {
        var sb = new StringBuilder();
        foreach (var c in s.Take(width)) sb.Append(Cell(c));
        if (s.Length > width) sb.Append("[grey]…[/]");
        return sb.ToString();
    }
}
