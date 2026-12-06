using System.Text;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Runner.Viz;

/// <summary>
/// The tree map with found squares drawn on it one by one (when the map fits on screen), then a
/// heat map of how many squares each tree is a corner of, the largest square, and squares by shape.
/// </summary>
public sealed class Day03Visualization : IVisualization
{
    private sealed record Square((int X, int Y)[] Corners)
    {
        public (int Across, int Down) Edge
        {
            get
            {
                var dx = Math.Abs(Corners[1].X - Corners[0].X);
                var dy = Math.Abs(Corners[1].Y - Corners[0].Y);
                return (Math.Max(dx, dy), Math.Min(dx, dy));
            }
        }

        public int Side2 => Edge.Across * Edge.Across + Edge.Down * Edge.Down;
    }

    public int Day => 3;

    public string Describe(int part) => part == 1
        ? "grid-aligned squares of trees, found from their top edge"
        : "squares of trees at any angle, found from any edge rotated 90°";

    public void Show(int part, string[] input, InputKind kind)
    {
        var grid = input.Where(l => l.Length > 0).ToArray();
        var squares = part == 1 ? Aligned(grid) : AnyAngle(grid);

        AnsiConsole.MarkupLine(part == 1
            ? "For every pair of trees in a row (a top edge of length s), check the two spots s rows down."
            : "For every pair of trees a, b: rotate b − a by 90° to get the other two corners and check both.");
        AnsiConsole.MarkupLine($"[grey]{grid.Length} rows × {grid.Max(r => r.Length)} columns, {squares.Count} squares.[/]");

        var corners = new Dictionary<(int, int), int>();
        foreach (var c in squares.SelectMany(s => s.Corners)) corners[c] = corners.GetValueOrDefault(c) + 1;
        var maxCorner = corners.Count == 0 ? 1 : corners.Values.Max();

        var fits = grid.Length + 8 <= AnsiConsole.Profile.Height;
        if (fits && squares.Count > 0)
        {
            AnsiConsole.MarkupLine(Pace.SkipHint + "\n");
            var shown = Math.Min(squares.Count, 30);
            AnsiConsole.Live(new Markup("")).Start(ctx =>
            {
                for (var i = 0; i < shown; i++)
                {
                    var sq = squares[i];
                    ctx.UpdateTarget(new Rows(Map(grid, null, 1, sq),
                        new Markup($"\nSquare {i + 1} of {squares.Count}: corners {string.Join(" ", sq.Corners.Select(c => $"({c.X},{c.Y})"))}, edge {sq.Edge.Across} across, {sq.Edge.Down} down")));
                    Pace.Wait(squares.Count <= 10 ? 1200 : 350);
                }
            });
        }
        else if (!fits)
        {
            AnsiConsole.MarkupLine("[grey]Map is taller than the terminal, so no step-by-step animation; showing the summary.[/]");
        }

        var largest = squares.MaxBy(s => s.Side2);
        AnsiConsole.WriteLine();
        AnsiConsole.Write(new Panel(Map(grid, corners, maxCorner, largest)).Header("trees by how many squares use them as a corner · largest square outlined").Border(BoxBorder.Rounded));
        AnsiConsole.MarkupLine($"[grey]·[/] empty  [grey50]#[/] tree in no square  {Palette.HeatLegend("1", $"{maxCorner} squares")}  [black on yellow]#[/] largest square's corners\n");

        var chart = new BarChart().Width(60).Label(part == 1 ? "squares by side length" : "squares by edge shape (across, down)");
        foreach (var group in squares.GroupBy(s => s.Edge).OrderByDescending(g => g.Count()).ThenBy(g => g.Key).Take(14))
            chart.AddItem(part == 1 ? $"{group.Key.Across}" : $"{group.Key.Across},{group.Key.Down}", group.Count(),
                group.Key.Down == 0 ? Color.Green : Color.DodgerBlue1);
        if (squares.Count > 0) AnsiConsole.Write(chart);
        if (part == 2) AnsiConsole.MarkupLine("[green]green[/] = grid-aligned (also counted in part 1), [dodgerblue1]blue[/] = tilted");

        AnsiConsole.MarkupLine($"\nSquares: [bold green]{squares.Count}[/]");
    }

    private static IRenderable Map(string[] grid, Dictionary<(int, int), int>? corners, int maxCorner, Square? highlight)
    {
        var edge = new HashSet<(int, int)>();
        var mark = highlight?.Corners.ToHashSet() ?? [];
        if (highlight is not null)
            for (var i = 0; i < 4; i++)
                foreach (var p in Line(highlight.Corners[i], highlight.Corners[(i + 1) % 4]))
                    edge.Add(p);

        var width = Math.Min(grid.Max(r => r.Length), AnsiConsole.Profile.Width - 6);
        var sb = new StringBuilder();
        for (var y = 0; y < grid.Length; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var tree = x < grid[y].Length && grid[y][x] == '#';
                if (mark.Contains((x, y))) sb.Append("[bold black on yellow]#[/]");
                else if (tree && corners is not null && corners.TryGetValue((x, y), out var n)) sb.Append(Palette.Paint(Palette.Heat(n / (double)maxCorner), "#"));
                else if (tree) sb.Append(corners is null ? "[green]#[/]" : "[grey50]#[/]");
                else if (edge.Contains((x, y))) sb.Append("[yellow]•[/]");
                else sb.Append("[grey15]·[/]");
            }

            if (y < grid.Length - 1) sb.Append('\n');
        }

        return new Markup(sb.ToString());
    }

    private static IEnumerable<(int, int)> Line((int X, int Y) a, (int X, int Y) b)
    {
        var steps = Math.Max(Math.Abs(b.X - a.X), Math.Abs(b.Y - a.Y));
        for (var i = 0; i <= steps; i++)
            yield return ((int)Math.Round(a.X + (b.X - a.X) * i / (double)steps), (int)Math.Round(a.Y + (b.Y - a.Y) * i / (double)steps));
    }

    private static List<Square> Aligned(string[] grid)
    {
        bool Tree(int r, int c) => r < grid.Length && c < grid[r].Length && grid[r][c] == '#';
        var found = new List<Square>();
        for (var row = 0; row < grid.Length; row++)
        {
            var trees = Enumerable.Range(0, grid[row].Length).Where(c => grid[row][c] == '#').ToList();
            for (var i = 0; i < trees.Count; i++)
            for (var j = i + 1; j < trees.Count; j++)
            {
                var (l, r) = (trees[i], trees[j]);
                var bottom = row + r - l;
                if (Tree(bottom, l) && Tree(bottom, r))
                    found.Add(new Square([(l, row), (r, row), (r, bottom), (l, bottom)]));
            }
        }

        return found;
    }

    private static List<Square> AnyAngle(string[] grid)
    {
        var trees = new List<(int X, int Y)>();
        for (var y = 0; y < grid.Length; y++)
        for (var x = 0; x < grid[y].Length; x++)
            if (grid[y][x] == '#') trees.Add((x, y));

        var isTree = trees.ToHashSet();
        var seen = new HashSet<string>();
        var found = new List<Square>();
        foreach (var a in trees)
        foreach (var b in trees)
        {
            if (a == b) continue;
            var (dx, dy) = (b.X - a.X, b.Y - a.Y);
            var c = (X: b.X - dy, Y: b.Y + dx);
            var d = (X: a.X - dy, Y: a.Y + dx);
            if (!isTree.Contains(c) || !isTree.Contains(d)) continue;
            if (seen.Add(string.Join(";", new[] { a, b, c, d }.Order())))
                found.Add(new Square([a, b, c, d]));
        }

        return found;
    }
}
