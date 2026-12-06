using System.Text;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Runner.Viz;

/// <summary>
/// The robot hopping along the repeating r o y g b v waypoints. Part 2 also shows the instructions
/// still to run and the greedy pick, and both parts end with how often each hop length was used.
/// </summary>
public sealed class Day02Visualization : IVisualization
{
    private const string Colors = "roygbv";

    private sealed record Move(int From, int To, int Steps, int[]? Remaining);

    public int Day => 2;

    public string Describe(int part) => part == 1
        ? "the robot hopping to the next waypoint of each colour, in program order"
        : "the robot greedily picking the instruction that sends it furthest";

    public void Show(int part, string[] input, InputKind kind)
    {
        var program = string.Concat(input.SelectMany(l => l).Where(c => !char.IsWhiteSpace(c)));
        var inOrder = InOrder(program);
        var greedy = Greedy(program);
        var moves = part == 1 ? inOrder : greedy;

        AnsiConsole.MarkupLine($"Program: {program.Length} instructions. Waypoints repeat {Waypoints(12)}… and the robot starts on red.");
        AnsiConsole.MarkupLine(part == 1
            ? "Each instruction moves to the next waypoint of that colour: 1 to 6 steps (6 when it's the colour you're on)."
            : "Instructions may run in any order. Greedy: take the remaining colour that is furthest ahead (own colour = 6).");
        AnsiConsole.MarkupLine(Pace.SkipHint + "\n");

        long total = 0;
        var used = new int[7];
        AnsiConsole.Live(new Markup("")).Start(ctx =>
        {
            for (var i = 0; i < moves.Count; i++)
            {
                var m = moves[i];
                total += m.Steps;
                used[m.Steps]++;
                ctx.UpdateTarget(Frame(m, i, moves.Count, total, used));
                Pace.Wait(i < 8 ? 900 : i < 30 ? 150 : 20);
            }
        });

        AnsiConsole.WriteLine();
        AnsiConsole.Write(new Columns(
            Histogram($"Part 1 · in order · {inOrder.Sum(x => x.Steps)}", inOrder),
            Histogram($"Part 2 · greedy · {greedy.Sum(x => x.Steps)}", greedy)).Collapse());
        AnsiConsole.MarkupLine("[grey]Same instructions, same number of hops; reordering only changes how long each hop is.[/]");
        AnsiConsole.MarkupLine($"\nTotal distance: [bold green]{total}[/]");
    }

    private static IRenderable Frame(Move m, int index, int count, long total, int[] used)
    {
        // Two cycles of waypoints; the robot starts in the first, the hop may run into the second.
        var track = new StringBuilder();
        var marks = new StringBuilder();
        for (var k = 0; k < 12; k++)
        {
            track.Append($"[black on {Palette.Hex(Palette.Rainbow(Colors[k % 6]))}] {Colors[k % 6]} [/] ");
            marks.Append(k == m.From ? " ● " : k == m.From + m.Steps ? "[bold] ▲ [/]" : k > m.From && k < m.From + m.Steps ? "[grey]━━━[/]" : "   ").Append(k > m.From && k < m.From + m.Steps ? "[grey]━[/]" : " ");
        }

        var lines = new List<IRenderable>
        {
            new Markup(track.ToString()),
            new Markup(marks.ToString()),
            new Markup($"\nMove {index + 1} of {count}: on {Name(m.From)}, instruction {Name(m.To)} → [bold]{m.Steps}[/] step{(m.Steps == 1 ? "" : "s")}    total [bold green]{total}[/]")
        };

        if (m.Remaining is { } left)
            lines.Add(new Markup("Still to run before this move: " + string.Join("  ",
                Colors.Select((c, i) => $"{Name(i)} ×{left[i]}")) + $"\n[grey]Furthest available colour from {Name(m.From)} is {m.Steps} ahead.[/]"));

        var chart = new BarChart().Width(50).Label("hops so far, by length");
        for (var s = 6; s >= 1; s--) chart.AddItem($"{s}", used[s], s == m.Steps ? Color.Yellow : Color.Grey);
        lines.Add(new Text(""));
        lines.Add(chart);
        return new Rows(lines);
    }

    private static string Name(int index) => Palette.Paint(Palette.Rainbow(Colors[index]), Colors[index].ToString());

    private static string Waypoints(int n) => string.Join(" ", Enumerable.Range(0, n).Select(k => Name(k % 6)));

    private static IRenderable Histogram(string title, List<Move> moves)
    {
        var chart = new BarChart().Width(40).Label(title);
        for (var s = 6; s >= 1; s--) chart.AddItem(s == 1 ? "1 step" : $"{s} steps", moves.Count(m => m.Steps == s), Palette.Heat(s / 6.0));
        return chart;
    }

    private static List<Move> InOrder(string program)
    {
        var moves = new List<Move>();
        var position = 0;
        foreach (var c in program)
        {
            var target = Colors.IndexOf(c);
            var steps = (target - position + 5) % 6 + 1;
            moves.Add(new Move(position, target, steps, null));
            position = target;
        }

        return moves;
    }

    private static List<Move> Greedy(string program)
    {
        var remaining = new int[6];
        foreach (var c in program) remaining[Colors.IndexOf(c)]++;

        var moves = new List<Move>();
        var position = 0;
        for (var left = program.Length; left > 0; left--)
            for (var steps = 6; steps >= 1; steps--)
            {
                var target = (position + steps) % 6;
                if (remaining[target] == 0) continue;
                moves.Add(new Move(position, target, steps, (int[])remaining.Clone()));
                remaining[target]--;
                position = target;
                break;
            }

        return moves;
    }
}
