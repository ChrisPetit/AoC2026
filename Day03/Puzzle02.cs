namespace Day03;

/// <summary>
/// Counts the squares at any rotation whose four corners are all trees (#).
/// </summary>
/// <remarks>
/// Take any two trees a and b as one edge of a square. Rotating the edge vector b - a by
/// 90 degrees, (dx, dy) -> (-dy, dx), gives the other two corners: b + rotated and a + rotated.
/// If both are trees, that's a square. Going over every ordered pair (a, b) finds each square
/// once per edge walked in the same turning direction, so 4 times; the total is divided by 4.
/// Grid-aligned squares are included too: they're just the case dy = 0.
/// </remarks>
public static class Puzzle02
{
    public static long Solve(string[] input)
    {
        var trees = new List<(int X, int Y)>();
        for (var y = 0; y < input.Length; y++)
        for (var x = 0; x < input[y].Length; x++)
            if (input[y][x] == '#')
                trees.Add((x, y));

        var isTree = trees.ToHashSet();

        long found = 0;
        foreach (var a in trees)
        foreach (var b in trees)
        {
            if (a == b) continue;

            var dx = b.X - a.X;
            var dy = b.Y - a.Y;
            var c = (b.X - dy, b.Y + dx);
            var d = (a.X - dy, a.Y + dx);

            if (isTree.Contains(c) && isTree.Contains(d))
                found++;
        }

        return found / 4;
    }
}
