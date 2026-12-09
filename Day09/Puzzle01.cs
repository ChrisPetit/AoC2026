namespace Day09;

public static class Puzzle01
{
    // Directions as bits.
    public const int Up = 1, Right = 2, Down = 4, Left = 8;

    public const string Shapes = "|-F7LJ";

    private static readonly int[] Connects = [Up | Down, Left | Right, Down | Right, Down | Left, Up | Right, Up | Left];
    private static readonly int[] BaseTime = [2, 3, 5, 7, 11, 13];
    private const int AllShapes = (1 << 6) - 1;

    private static readonly (int Bit, int Dr, int Dc, int Opposite)[] Directions =
        [(Up, -1, 0, Down), (Right, 0, 1, Left), (Down, 1, 0, Up), (Left, 0, -1, Right)];

    public static long Solve(string[] input) => PrintTime(Deduce(input));

    public static long PrintTime(string[] board)
    {
        long total = 0;
        for (var r = 0; r < board.Length; r++)
        for (var c = 0; c < board[r].Length; c++)
        {
            var shape = Shapes.IndexOf(board[r][c]);
            if (shape >= 0) total += BaseTime[shape] * (1L + r + 1000L * c);
        }
        return total;
    }

    public static string[] Deduce(string[] input) => Board(Possibilities(input), input);

    /// <summary>
    /// The shapes each tile could still be, as a bitmask over <see cref="Shapes"/> (0 for obstructions).
    /// Repeatedly drops a shape from a tile when a neighbour rules it out: a tile connects towards a
    /// neighbour only if the neighbour can connect back, and stays closed only if the neighbour can too.
    /// </summary>
    public static int[,] Possibilities(string[] input, Action<int[,]>? afterRound = null)
    {
        var lines = input.Where(l => l.Length > 0).ToArray();
        int rows = lines.Length, cols = lines[0].Length;
        var domain = new int[rows, cols];
        for (var r = 0; r < rows; r++)
        for (var c = 0; c < cols; c++)
            domain[r, c] = lines[r][c] switch
            {
                '#' => 0,
                '.' => AllShapes,
                var ch when Shapes.IndexOf(ch) is var s and >= 0 => 1 << s,
                var ch => throw new FormatException($"Unknown tile '{ch}' at {r},{c}")
            };

        var changed = true;
        while (changed)
        {
            changed = false;
            for (var r = 0; r < rows; r++)
            for (var c = 0; c < cols; c++)
            {
                if (domain[r, c] == 0) continue;
                var keep = domain[r, c];
                foreach (var (bit, dr, dc, opposite) in Directions)
                {
                    int nr = r + dr, nc = c + dc;
                    var neighbour = nr >= 0 && nr < rows && nc >= 0 && nc < cols ? domain[nr, nc] : 0;
                    var canOpen = Any(neighbour, opposite, open: true);
                    var canClose = neighbour == 0 || Any(neighbour, opposite, open: false);
                    for (var s = 0; s < 6; s++)
                        if ((keep & (1 << s)) != 0 && ((Connects[s] & bit) != 0 ? !canOpen : !canClose))
                            keep &= ~(1 << s);
                }

                if (keep == 0)
                    throw new InvalidOperationException($"No shape fits the tile at row {r}, column {c}.");
                if (keep != domain[r, c])
                {
                    domain[r, c] = keep;
                    changed = true;
                }
            }

            if (changed) afterRound?.Invoke(domain);
        }

        return domain;
    }

    public static string[] Board(int[,] domain, string[] input)
    {
        var lines = input.Where(l => l.Length > 0).ToArray();
        return lines.Select((line, r) => new string(line.Select((ch, c) =>
            ch == '#' ? '#' : IsSingle(domain[r, c]) ? Shapes[System.Numerics.BitOperations.TrailingZeroCount(domain[r, c])] : '.').ToArray())).ToArray();
    }

    private static bool IsSingle(int mask) => mask != 0 && (mask & (mask - 1)) == 0;

    // Does any shape in the mask have (open) or lack (closed) a connection in the direction?
    private static bool Any(int mask, int direction, bool open)
    {
        for (var s = 0; s < 6; s++)
            if ((mask & (1 << s)) != 0 && ((Connects[s] & direction) != 0) == open)
                return true;
        return false;
    }
}
