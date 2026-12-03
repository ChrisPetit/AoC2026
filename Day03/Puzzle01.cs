namespace Day03;

/// <summary>
/// Counts the grid-aligned squares whose four corners are all trees (#).
/// </summary>
/// <remarks>
/// Every square has a top edge: two trees in the same row, a distance s apart. So for each
/// pair of trees in a row, the square with that top edge exists exactly when the two
/// positions s rows further down are also trees. Each square is counted once, by its top edge.
/// </remarks>
public static class Puzzle01
{
    public static long Solve(string[] input)
    {
        var grid = input.Where(line => line.Length > 0).ToArray();
        long squares = 0;

        for (var row = 0; row < grid.Length; row++)
        {
            var trees = Enumerable.Range(0, grid[row].Length).Where(col => grid[row][col] == '#').ToList();

            for (var i = 0; i < trees.Count; i++)
            for (var j = i + 1; j < trees.Count; j++)
            {
                var left = trees[i];
                var right = trees[j];
                var bottom = row + (right - left);
                if (bottom >= grid.Length) continue;

                if (IsTree(grid, bottom, left) && IsTree(grid, bottom, right))
                    squares++;
            }
        }

        return squares;
    }

    private static bool IsTree(string[] grid, int row, int col) =>
        col < grid[row].Length && grid[row][col] == '#';
}
