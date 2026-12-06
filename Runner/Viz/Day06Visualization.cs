using System.Text;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Runner.Viz;

/// <summary>
/// Part 1: the grid peeled ring by ring (lights with fewer than 4 wires) down to the middle light.
/// Part 2: the grid as first laid out, then flipped/rotated and moved so lights 1, 2, 3 hit their targets.
/// </summary>
public sealed class Day06Visualization : IVisualization
{
    private static readonly (long X, long Y)[] ExampleTargets = [(11, 20), (10, 22), (12, 20)];
    private const long ExampleId = 7;

    public int Day => 6;

    public string Describe(int part) => part == 1
        ? "peeling the outer ring of lights until only the middle is left"
        : "laying the grid out, then turning it so lights 1, 2 and 3 land on their targets";

    public void Show(int part, string[] input, InputKind kind)
    {
        var graph = Day06.Puzzle01.ParseGraph(input);
        var layout = Day06.Puzzle02.Layout(graph);
        if (part == 1) ShowPart1(graph, layout);
        else ShowPart2(graph, layout);
    }

    private static void ShowPart1(Dictionary<long, HashSet<long>> graph, Dictionary<long, (long X, long Y)> layout)
    {
        var rings = new List<List<long>>();
        var g = graph.ToDictionary(kv => kv.Key, kv => kv.Value.ToHashSet());
        while (g.Count > 1)
        {
            var ring = g.Where(kv => kv.Value.Count < 4).Select(kv => kv.Key).ToList();
            if (ring.Count == 0 || ring.Count == g.Count) break;
            rings.Add(ring);
            foreach (var light in ring)
            {
                foreach (var n in g[light]) g[n].Remove(light);
                g.Remove(light);
            }
        }

        var middle = g.Count == 1 ? g.Keys.Single() : (long?)null;
        var side = (int)Math.Round(Math.Sqrt(graph.Count));
        AnsiConsole.MarkupLine($"{graph.Count} lights = {side}×{side}. Inner lights have 4 wires; the outer ring has fewer (corners 2, edges 3).");
        AnsiConsole.MarkupLine("Removing the outer ring leaves a smaller square with the same property, so repeat until one light is left.");
        AnsiConsole.MarkupLine("[grey]The grid is drawn in an arbitrary orientation here; part 2 fixes it.[/]");
        AnsiConsole.MarkupLine(Pace.SkipHint + "\n");

        var removed = new HashSet<long>();
        var state = new Dictionary<long, string>();
        IRenderable Frame(string caption) => new Rows(Draw(graph, layout, id => state.GetValueOrDefault(id, "aqua")), new Markup("\n" + caption));

        AnsiConsole.Live(Frame($"{graph.Count} lights")).Start(ctx =>
        {
            for (var step = 0; step < rings.Count; step++)
            {
                Pace.Wait(600);
                foreach (var id in rings[step]) state[id] = "red";
                ctx.UpdateTarget(Frame($"Step {step + 1}: [red]{rings[step].Count} lights[/] have fewer than 4 wires left → outer ring"));
                Pace.Wait(700);
                foreach (var id in rings[step])
                {
                    state[id] = "grey19";
                    removed.Add(id);
                }

                ctx.UpdateTarget(Frame($"Step {step + 1}: removed, {graph.Count - removed.Count} lights left"));
            }

            if (middle is { } m)
            {
                state[m] = "black on yellow";
                ctx.UpdateTarget(Frame($"Middle light: [bold black on yellow] {m} [/]"));
            }
        });

        if (middle is null) AnsiConsole.MarkupLine("[red]No single middle light (even side length?).[/]");
    }

    private static void ShowPart2(Dictionary<long, HashSet<long>> graph, Dictionary<long, (long X, long Y)> layout)
    {
        var real = graph.ContainsKey(Day06.Puzzle02.DefaultId);
        var targets = real ? Day06.Puzzle02.DefaultTargets : ExampleTargets;
        var id = real ? Day06.Puzzle02.DefaultId : ExampleId;
        var place = Day06.Puzzle02.Orientation(layout, targets);
        var final = layout.ToDictionary(kv => kv.Key, kv => place(kv.Value));

        var styles = new Dictionary<long, string> { [1] = "bold white on red", [2] = "bold white on green", [3] = "bold white on blue", [id] = "bold black on yellow" };
        string Style(long light) => styles.GetValueOrDefault(light, "grey50");

        var origin = place((0, 0));
        var ex = place((1, 0));
        var ey = place((0, 1));
        var stepX = (X: ex.X - origin.X, Y: ex.Y - origin.Y);
        var stepY = (X: ey.X - origin.X, Y: ey.Y - origin.Y);

        AnsiConsole.MarkupLine("1. Lay the grid out on columns and rows, starting from any corner (left).");
        AnsiConsole.MarkupLine("2. Lights 1, 2 and 3 fix the flip, rotation and spacing; light 1 fixes the shift (right).");
        AnsiConsole.MarkupLine($"[grey]Right-hand grid: x grows to the right, y grows downward. Turn applied: {Describe(stepX, stepY)}.[/]\n");

        var minX = final.Values.Min(p => p.X);
        var minY = final.Values.Min(p => p.Y);
        var maxX = final.Values.Max(p => p.X);
        var maxY = final.Values.Max(p => p.Y);
        var left = new Panel(Draw(graph, layout, Style)).Header("laid out").Border(BoxBorder.Rounded);
        var right = new Panel(Draw(graph, final, Style)).Header("oriented").Border(BoxBorder.Rounded);
        AnsiConsole.Write(new Columns(left, right).Collapse());
        AnsiConsole.MarkupLine($"[grey]Oriented grid spans x {minX}…{maxX}, y {minY}…{maxY}.[/]\n");

        var table = new Table().Border(TableBorder.Rounded).AddColumn("Light").AddColumn("Laid out at").AddColumn("Placed at");
        foreach (var light in new[] { 1L, 2L, 3L, id })
            table.AddRow($"[{Style(light)}] {light} [/]", $"{layout[light].X},{layout[light].Y}",
                light == id ? $"[bold green]{final[light].X},{final[light].Y}[/]" : $"{final[light].X},{final[light].Y}");
        AnsiConsole.Write(table);
        AnsiConsole.MarkupLine($"\nOne column right in the layout = a move of ({stepX.X},{stepX.Y}); one row down = ({stepY.X},{stepY.Y}).");
        AnsiConsole.MarkupLine($"Light {id} ends up at [bold green]{final[id].X},{final[id].Y}[/].");
    }

    /// <summary>Names the flip/rotation given where the layout's x and y unit steps end up (y down).</summary>
    private static string Describe((long X, long Y) ex, (long X, long Y) ey)
    {
        var s = Math.Max(Math.Abs(ex.X), Math.Abs(ex.Y));
        if (s == 0) return "degenerate";
        var key = (Math.Sign(ex.X), Math.Sign(ex.Y), Math.Sign(ey.X), Math.Sign(ey.Y));
        var name = key switch
        {
            (1, 0, 0, 1) => "none",
            (0, 1, -1, 0) => "rotate 90° clockwise",
            (-1, 0, 0, -1) => "rotate 180°",
            (0, -1, 1, 0) => "rotate 90° anticlockwise",
            (-1, 0, 0, 1) => "mirror left↔right",
            (1, 0, 0, -1) => "mirror top↔bottom",
            (0, 1, 1, 0) => "mirror along the ↘ diagonal",
            (0, -1, -1, 0) => "mirror along the ↗ diagonal",
            _ => "not a grid turn"
        };
        return s == 1 ? name : $"{name}, spacing {s}";
    }

    /// <summary>Small grids: IDs with wires, like the puzzle text. Large grids: one pixel per light.</summary>
    private static IRenderable Draw(Dictionary<long, HashSet<long>> graph, Dictionary<long, (long X, long Y)> pos, Func<long, string> style)
    {
        var minX = pos.Values.Min(p => p.X);
        var minY = pos.Values.Min(p => p.Y);
        var w = (int)(pos.Values.Max(p => p.X) - minX + 1);
        var h = (int)(pos.Values.Max(p => p.Y) - minY + 1);
        var at = pos.ToDictionary(kv => kv.Value, kv => kv.Key);

        if (w <= 9 && h <= 9)
        {
            var cell = pos.Keys.Max(k => k.ToString().Length);
            var sb = new StringBuilder();
            for (var y = 0; y < h; y++)
            {
                var below = new StringBuilder();
                for (var x = 0; x < w; x++)
                {
                    if (!at.TryGetValue((minX + x, minY + y), out var light))
                    {
                        sb.Append(new string(' ', cell + 2));
                        below.Append(new string(' ', cell + 2));
                        continue;
                    }

                    sb.Append($"[{style(light)}]{light.ToString().PadLeft(cell)}[/]");
                    var right = at.GetValueOrDefault((minX + x + 1, minY + y), -1);
                    sb.Append(graph[light].Contains(right) ? "[grey50]--[/]" : "  ");
                    var down = at.GetValueOrDefault((minX + x, minY + y + 1), -1);
                    below.Append(new string(' ', cell - 1)).Append(graph[light].Contains(down) ? "[grey50]|[/]" : " ").Append("  ");
                }

                sb.Append('\n');
                if (y < h - 1) sb.Append(below).Append('\n');
            }

            return new Markup(sb.ToString().TrimEnd('\n'));
        }

        var pixels = new Color?[w, h];
        foreach (var (light, p) in pos)
            pixels[p.X - minX, p.Y - minY] = StyleColor(style(light));
        return Pixels.Render(pixels);
    }

    private static Color StyleColor(string style)
    {
        if (style.Contains("on red") || style == "red") return Color.Red;
        if (style.Contains("on green")) return Color.Green;
        if (style.Contains("on blue")) return Color.DodgerBlue1;
        if (style.Contains("on yellow")) return Color.Yellow;
        if (style == "aqua") return Color.Aqua;
        if (style == "grey19") return new Color(48, 48, 48);
        return new Color(110, 110, 110);
    }
}
