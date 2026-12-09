using System.Text;
using Spectre.Console;
using Spectre.Console.Rendering;
using Day09;

namespace Runner.Viz;

/// <summary>
/// Part 1: rounds of deduction filling in damaged traces, each tile coloured by the round it was settled in.
/// Part 2: the same for the single-loop rules (two connections per tile, no small loops), then the whole loop
/// coloured from start to end so its path can be followed.
/// Small boards (the examples) are drawn with box-drawing traces; large ones as a map, one pixel per tile.
/// </summary>
public sealed class Day09Visualization : IVisualization
{
    private static readonly Color Obstruction = new(120, 45, 45);
    private static readonly Color Given = new(210, 210, 210);
    private static readonly Color Damaged = Palette.Faint;

    public int Day => 9;

    public string Describe(int part) => part == 1
        ? "rounds of deduction filling in damaged traces, coloured by the round each was settled in"
        : "the single-loop rules settling every trace, then the finished loop coloured along its path";

    public void Show(int part, string[] input, InputKind kind)
    {
        var lines = input.Where(l => l.Length > 0).ToArray();
        var damaged = lines.Sum(l => l.Count(ch => ch == '.'));
        AnsiConsole.MarkupLine($"A {lines[0].Length}×{lines.Length} board: {lines.Sum(l => l.Count(ch => ch == '#'))} obstructions, " +
                               $"{lines.Sum(l => l.Count(ch => Puzzle01.Shapes.Contains(ch)))} intact traces, {damaged} damaged.");

        var boards = new List<(string[] Board, string Why)> { (lines, "The board as sketched.") };
        if (part == 1)
        {
            AnsiConsole.MarkupLine("Each round, a damaged tile drops every shape a neighbour rules out: it can only connect to a neighbour");
            AnsiConsole.MarkupLine("that can connect back, and the edge and obstructions can't connect. One shape left → deduced.");
            Puzzle01.Possibilities(lines, domain => boards.Add((Puzzle01.Board(domain, lines), "shapes ruled out by neighbours")));
        }
        else
        {
            AnsiConsole.MarkupLine("Every tile is a trace, so every tile has exactly two connections, and together they form one loop:");
            AnsiConsole.MarkupLine("a connection that would close a smaller loop is ruled out. Guesses (with backtracking) only if stuck.");
            var loop = new Puzzle02.Loop(lines);
            var start = loop.Start();
            boards.Add((loop.Board(start), "tiles between two intact traces pointing at them"));
            // A rule that changes no tile's shape (e.g. ruling out a connection) is reported with the next one that does.
            var pending = "";
            loop.OnProgress = (state, why) =>
            {
                var board = loop.Board(state);
                if (board.SequenceEqual(boards[^1].Board))
                {
                    pending = why;
                    return;
                }
                boards.Add((board, pending.Length > 0 ? $"{pending}, then two connections per tile" : why));
                pending = "";
            };
            if (loop.Search(start) is null)
            {
                AnsiConsole.MarkupLine("[red]No single loop fits this board.[/]");
                return;
            }
        }

        // The round in which each tile was first settled (0 = intact from the start).
        int rows = lines.Length, cols = lines[0].Length;
        var settled = new int[rows, cols];
        for (var r = 0; r < rows; r++)
        for (var c = 0; c < cols; c++)
            settled[r, c] = lines[r][c] == '.' ? -1 : 0;

        var rounds = boards.Count - 1;
        AnsiConsole.MarkupLine($"[grey]{Palette.Paint(Given, "■")} intact  {Palette.Paint(Obstruction, "■")} obstruction  " +
                               $"{Palette.Paint(Damaged, "■")} unknown   settled in round[/] {Palette.HeatLegend("1", rounds.ToString())}\n");

        var total = 0;
        var delay = rounds <= 15 ? 900 : Math.Max(200, 12000 / rounds);
        Pace.Animate(Frame(lines, settled, rounds, "The board as sketched."), show =>
        {
            for (var round = 1; round <= rounds; round++)
            {
                var (board, why) = boards[round];
                var fresh = 0;
                for (var r = 0; r < rows; r++)
                for (var c = 0; c < cols; c++)
                    if (settled[r, c] < 0 && board[r][c] != '.')
                    {
                        settled[r, c] = round;
                        fresh++;
                    }
                total += fresh;

                Pace.Wait(delay);
                show(Frame(board, settled, rounds, $"Round {round}: [bold]+{fresh}[/] tiles ({total}/{damaged} damaged) · {why}"));
            }

            var final = boards[^1].Board;
            var time = Puzzle01.PrintTime(final);
            if (part == 1)
            {
                Pace.Wait(delay);
                show(Frame(final, settled, rounds,
                    $"{total}/{damaged} damaged traces deduced, {damaged - total} unknown · print time [bold]{time}[/] µs"));
            }
            else
            {
                Pace.Wait(delay * 2);
                var order = LoopOrder(final);
                show(Frame(final, settled, rounds,
                    $"One loop through all {order.Count(o => o >= 0)} traces, coloured start → end · print time [bold]{time}[/] µs",
                    order));
            }
        });
    }

    private static IRenderable Frame(string[] board, int[,] settled, int rounds, string caption, int[]? order = null)
    {
        int rows = board.Length, cols = board[0].Length;
        var loopLength = order?.Max() + 1 ?? 1;

        Color Colour(int r, int c) =>
            board[r][c] == '#' ? Obstruction
            : order is not null ? Palette.Heat((double)order[r * cols + c] / loopLength)
            : settled[r, c] switch
            {
                < 0 => Damaged,
                0 => Given,
                var round => Palette.Heat(rounds <= 1 ? 1 : (double)(round - 1) / (rounds - 1))
            };

        IRenderable picture = cols <= 60 && rows <= 40 ? Traces(board, Colour) : Map(board, settled, Colour);
        return new Rows(picture, new Markup("\n" + caption));
    }

    private static Markup Traces(string[] board, Func<int, int, Color> colour)
    {
        var text = new StringBuilder();
        for (var r = 0; r < board.Length; r++)
        {
            if (r > 0) text.Append('\n');
            for (var c = 0; c < board[r].Length; c++)
            {
                // Horizontal pieces are doubled so the board isn't squashed sideways.
                var (glyph, right) = board[r][c] switch
                {
                    '|' => ("│", ' '), '-' => ("─", '─'), 'F' => ("┌", '─'), '7' => ("┐", ' '),
                    'L' => ("└", '─'), 'J' => ("┘", ' '), '#' => ("█", '█'), _ => ("·", ' ')
                };
                text.Append(Palette.Paint(colour(r, c), glyph + right));
            }
        }
        return new Markup(text.ToString());
    }

    // One pixel per tile, or per block of tiles when the board is wider than the terminal; a block
    // shows its most recently settled tile.
    private static Markup Map(string[] board, int[,] settled, Func<int, int, Color> colour)
    {
        int rows = board.Length, cols = board[0].Length;
        var scale = (int)Math.Ceiling(cols / (double)Width());
        var pixels = new Color?[(cols + scale - 1) / scale, (rows + scale - 1) / scale];
        var best = new int[pixels.GetLength(0), pixels.GetLength(1)];
        for (var r = 0; r < rows; r++)
        for (var c = 0; c < cols; c++)
        {
            int x = c / scale, y = r / scale;
            var rank = board[r][c] == '#' ? 0 : settled[r, c] + 2;
            if (pixels[x, y] is not null && rank <= best[x, y]) continue;
            best[x, y] = rank;
            pixels[x, y] = colour(r, c);
        }
        return Pixels.Render(pixels);
    }

    // Position of each tile along the loop (−1 for obstructions), following connections from the first trace.
    private static int[] LoopOrder(string[] board)
    {
        int rows = board.Length, cols = board[0].Length;
        var order = Enumerable.Repeat(-1, rows * cols).ToArray();
        var start = Array.FindIndex(Enumerable.Range(0, rows * cols).ToArray(), i => board[i / cols][i % cols] != '#');
        if (start < 0) return order;

        int previous = -1, current = start, index = 0;
        while (order[current] < 0)
        {
            order[current] = index++;
            int r = current / cols, c = current % cols;
            var next = Neighbours(board[r][c], r, c, cols).FirstOrDefault(n => n != previous && n >= 0, -1);
            if (next < 0) break;
            previous = current;
            current = next;
        }
        return order;
    }

    private static IEnumerable<int> Neighbours(char shape, int r, int c, int cols)
    {
        var up = (r - 1) * cols + c;
        var down = (r + 1) * cols + c;
        var left = r * cols + c - 1;
        var right = r * cols + c + 1;
        return shape switch
        {
            '|' => [up, down], '-' => [left, right], 'F' => [down, right],
            '7' => [down, left], 'L' => [up, right], 'J' => [up, left], _ => []
        };
    }

    private static int Width()
    {
        try
        {
            return Math.Max(20, Console.WindowWidth - 2);
        }
        catch (IOException)
        {
            return 160;
        }
    }
}
