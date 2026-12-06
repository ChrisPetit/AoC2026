namespace Day06;

/// <summary>
/// Places the grid so lights 1, 2 and 3 land on given coordinates, then reports where another light ends up.
/// </summary>
/// <remarks>
/// First the grid is laid out on integer (column, row) coordinates: start at a corner, walk the edge
/// to get row 0, and each next row is the one unvisited neighbour of each light in the row above.
/// Any flip/rotation (with any uniform spacing) plus a shift is an affine map, so it is fixed by three
/// points. With d1 = g2 - g1 and d2 = g3 - g1 in layout space, a light at g1 + a*d1 + b*d2 goes to
/// t1 + a*(t2 - t1) + b*(t3 - t1). a and b come from Cramer's rule; everything stays in integers by
/// multiplying through by the determinant and dividing once at the end.
/// </remarks>
public static class Puzzle02
{
    public static readonly (long X, long Y)[] DefaultTargets = [(47, 30), (29, 59), (56, 35)];
    public const long DefaultId = 2026;

    public static string Solve(string[] input) => Solve(input, DefaultTargets, DefaultId);

    public static string Solve(string[] input, (long X, long Y)[] targets, long id)
    {
        var layout = Layout(Puzzle01.ParseGraph(input));
        var (x, y) = Orientation(layout, targets)(layout[id]);
        return $"{x},{y}";
    }

    /// <summary>
    /// Returns the map from layout coordinates to final coordinates that puts lights 1, 2 and 3 on
    /// <paramref name="targets"/>.
    /// </summary>
    public static Func<(long X, long Y), (long X, long Y)> Orientation(
        Dictionary<long, (long X, long Y)> layout, (long X, long Y)[] targets)
    {
        var (g1, g2, g3) = (layout[1], layout[2], layout[3]);
        var d1 = (X: g2.X - g1.X, Y: g2.Y - g1.Y);
        var d2 = (X: g3.X - g1.X, Y: g3.Y - g1.Y);
        var det = d1.X * d2.Y - d2.X * d1.Y;
        if (det == 0) throw new InvalidOperationException("Lights 1, 2 and 3 are collinear; orientation is ambiguous.");

        var (t1, t2, t3) = (targets[0], targets[1], targets[2]);
        return g =>
        {
            var v = (X: g.X - g1.X, Y: g.Y - g1.Y);
            var a = d2.Y * v.X - d2.X * v.Y; // a * det
            var b = d1.X * v.Y - d1.Y * v.X; // b * det
            return (Divide(t1.X * det + a * (t2.X - t1.X) + b * (t3.X - t1.X), det),
                Divide(t1.Y * det + a * (t2.Y - t1.Y) + b * (t3.Y - t1.Y), det));
        };
    }

    public static Dictionary<long, (long X, long Y)> Layout(Dictionary<long, HashSet<long>> graph)
    {
        var corner = graph.First(kv => kv.Value.Count == 2).Key;
        var placed = new HashSet<long> { corner };

        // Row 0: walk the edge from the corner through lights with fewer than 4 neighbours.
        var row = new List<long> { corner };
        while (true)
        {
            var next = graph[row[^1]].Where(n => !placed.Contains(n) && graph[n].Count < 4).ToList();
            if (next.Count == 0) break;
            // At the start corner both neighbours qualify; just pick one as the row direction.
            row.Add(next[0]);
            placed.Add(next[0]);
            if (graph[next[0]].Count == 2) break; // reached the far corner
        }

        var layout = new Dictionary<long, (long X, long Y)>();
        for (var y = 0; row.Count > 0; y++)
        {
            for (var x = 0; x < row.Count; x++) layout[row[x]] = (x, y);

            var nextRow = new List<long>();
            foreach (var light in row)
            {
                var below = graph[light].Where(n => !placed.Contains(n)).ToList();
                if (below.Count == 0) break;
                if (below.Count > 1) throw new InvalidOperationException($"Light {light} has {below.Count} unplaced neighbours.");
                nextRow.Add(below[0]);
                placed.Add(below[0]);
            }

            if (nextRow.Count != 0 && nextRow.Count != row.Count)
                throw new InvalidOperationException("Rows have different lengths; not a square grid.");
            row = nextRow;
        }

        if (layout.Count != graph.Count) throw new InvalidOperationException("Not every light was placed.");
        return layout;
    }

    private static long Divide(long numerator, long det) =>
        numerator % det == 0 ? numerator / det : throw new InvalidOperationException($"Non-integer coordinate {numerator}/{det}.");
}
