using System.Numerics;

namespace Day05;

/// <summary>
/// Sums every distinct value the fancy microwave can show with any number of presses on a four-digit screen.
/// </summary>
/// <remarks>
/// A press whose result would exceed 9999 does nothing, so it never yields a new value. That keeps the
/// state space at most 10,000 values: a plain flood fill from 0 until no new value appears.
/// </remarks>
public static class Puzzle02
{
    private const int MaxDisplay = 9999;

    public static long Solve(string[] input)
    {
        var buttons = Puzzle01.ParseButtons(input);
        var seen = new HashSet<int> { 0 };
        var queue = new Queue<int>([0]);
        while (queue.TryDequeue(out var value))
        {
            foreach (var button in buttons)
            {
                var result = button(value);
                if (result <= MaxDisplay && seen.Add((int)result))
                    queue.Enqueue((int)result);
            }
        }

        return seen.Sum(v => (long)v);
    }
}
