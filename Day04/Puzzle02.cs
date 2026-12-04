namespace Day04;

/// <summary>
/// Treats the whole input as one barcode (newlines removed) and finds its shortest instruction list.
/// </summary>
/// <remarks>
/// Same check as part 1, just on the joined string: the smallest p for which every residue class
/// mod p holds at most one distinct known color.
/// </remarks>
public static class Puzzle02
{
    public static long Solve(string[] input) =>
        Puzzle01.ShortestPeriod(string.Concat(input));
}
