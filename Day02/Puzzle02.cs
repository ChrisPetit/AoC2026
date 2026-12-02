namespace Day02;

/// <summary>
/// Same waypoints as part 1 (r, o, y, g, b, v repeating, starting on red), but the
/// program's instructions may be reordered. Before each move the robot greedily
/// takes the remaining instruction that sends it furthest: its own colour (6 steps),
/// otherwise the colour just behind it (5 steps), and so on down to the colour
/// just ahead (1 step). Returns the total distance travelled.
/// </summary>
public static class Puzzle02
{
    private const string Colors = "roygbv";

    public static long Solve(string[] input)
    {
        var remaining = new int[Colors.Length];
        foreach (var instruction in input.SelectMany(line => line).Where(c => !char.IsWhiteSpace(c)))
        {
            var index = Colors.IndexOf(instruction);
            if (index < 0)
                throw new FormatException($"Unknown waypoint colour '{instruction}'.");
            remaining[index]++;
        }

        var position = 0; // the robot starts on red
        long distance = 0;
        var left = remaining.Sum();

        while (left > 0)
        {
            // Try distances from furthest (6, own colour) to nearest (1, next colour).
            for (var steps = Colors.Length; steps >= 1; steps--)
            {
                var target = (position + steps) % Colors.Length;
                if (remaining[target] == 0) continue;

                remaining[target]--;
                left--;
                distance += steps;
                position = target;
                break;
            }
        }

        return distance;
    }
}
