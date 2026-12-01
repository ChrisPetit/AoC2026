namespace Day01;

/// <summary>
/// Counts how often each container ID occurs in the input (one ID per line),
/// takes the three IDs that occur most often, and returns their product.
/// </summary>
public static class Puzzle01
{
    public static long Solve(string[] input)
    {
        return input
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(line => long.Parse(line.Trim()))
            .CountBy(id => id)
            .OrderByDescending(pair => pair.Value)
            .Take(3)
            .Aggregate(1L, (product, pair) => product * pair.Key);
    }
}
