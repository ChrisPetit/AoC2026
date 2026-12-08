namespace Day08;

public static class Puzzle02
{
    public const long Shift = 100_000_000_000_000;

    public static string Solve(string[] input)
    {
        var (seed, start, length) = Puzzle01.Parse(input);
        return Puzzle01.Password(seed, start + Shift, length);
    }
}
