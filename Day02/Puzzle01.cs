namespace Day02;

/// <summary>
/// The waypoints repeat in the colour order r, o, y, g, b, v and the robot starts
/// on a red waypoint. Each instruction is a colour, and the robot moves forward to
/// the next waypoint of that colour. That waypoint is always 1 to 6 steps ahead;
/// asking for the colour the robot is already on means a full cycle of 6.
/// Returns the total distance travelled.
/// </summary>
public static class Puzzle01
{
    private const string Colors = "roygbv";

    public static long Solve(string[] input)
    {
        var position = 0; // index into Colors; the robot starts on red
        long distance = 0;

        foreach (var instruction in input.SelectMany(line => line).Where(c => !char.IsWhiteSpace(c)))
        {
            var target = Colors.IndexOf(instruction);
            if (target < 0)
                throw new FormatException($"Unknown waypoint colour '{instruction}'.");

            var steps = (target - position + Colors.Length - 1) % Colors.Length + 1;
            distance += steps;
            position = target;
        }

        return distance;
    }
}
