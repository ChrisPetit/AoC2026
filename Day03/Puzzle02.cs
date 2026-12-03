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

        var found = (from a in trees
            from b in trees
            where a != b
            let dx = b.X - a.X
            let dy = b.Y - a.Y
            let c = (b.X - dy, b.Y + dx)
            let d = (a.X - dy, a.Y + dx)
            where isTree.Contains(c) && isTree.Contains(d)
            select c).LongCount();

        return found / 4;
    }
}
