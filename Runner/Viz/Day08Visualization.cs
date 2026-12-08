using System.Text;
using Spectre.Console;
using Spectre.Console.Rendering;
using Day08;

namespace Runner.Viz;

/// <summary>
/// Part 1: the string growing step by step like the puzzle's diagram: the letters each step copies, and where
/// they land reversed, until the password fits; then the password is marked.
/// Part 2: the string is far too long to build, so each password letter is followed back through the
/// copies that made it, one hop at a time, until it lands in the seed.
/// Letters are coloured by the seed letter they are a copy of.
/// </summary>
public sealed class Day08Visualization : IVisualization
{
    private static readonly Color[] SeedColours =
    [
        Palette.Rainbow('r'), Palette.Rainbow('o'), Palette.Rainbow('y'), Palette.Rainbow('g'),
        Palette.Rainbow('b'), Palette.Rainbow('v'), new(255, 105, 180), new(0, 200, 200),
        new(170, 120, 70), new(200, 200, 200)
    ];

    public int Day => 8;

    public string Describe(int part) => part == 1
        ? "the string growing step by step, copied letters and where they land, until the password fits"
        : "each password letter followed back through the copies that made it, down to the seed";

    public void Show(int part, string[] input, InputKind kind)
    {
        var (seed, start, length) = Puzzle01.Parse(input);
        if (part == 1) ShowPart1(seed, start, length);
        else ShowPart2(seed, start + Puzzle02.Shift, length);
    }

    private static void ShowPart1(string seed, long start, long length)
    {
        var end = start + length - 1;
        if (end > 20_000)
        {
            AnsiConsole.MarkupLine($"[red]The password ends at letter {end:N0}; too long to draw. Part 2's view follows letters back instead.[/]");
            return;
        }

        var colour = SeedColourMap(seed);
        // Each letter remembers which seed letter it is a copy of, so its colour follows it around.
        var origin = Enumerable.Range(0, seed.Length).ToList();
        var steps = 0;
        for (long total = seed.Length; total < end; total += ++steps) { }

        AnsiConsole.MarkupLine($"Seed [bold]{seed}[/] ({seed.Length} letters). Step N copies the N letters starting at letter N to the end, reversed.");
        AnsiConsole.MarkupLine($"The password is letters {start:N0}–{end:N0}, so the string needs {steps} steps. Colours: which seed letter each letter is a copy of.");
        AnsiConsole.MarkupLine($"[black on yellow] copied [/] [grey]letters this step reads[/]   [black on white] new [/] [grey]where they land[/]\n");

        var width = Width();
        IRenderable Frame(string caption, Func<int, string?> background) =>
            new Rows(new Markup(Text(seed, origin, colour, width, background)), new Markup("\n" + caption));

        var delay = steps <= 15 ? 1000 : Math.Max(120, 12000 / steps);
        Pace.Animate(Frame("The seed.", _ => null), show =>
        {
            for (var n = 1; n <= steps; n++)
            {
                var from = n - 1; // 0-based start of the letters this step copies
                var before = origin.Count;
                for (var i = from + n - 1; i >= from; i--) origin.Add(origin[i]);

                var step = n;
                Pace.Wait(delay);
                show(Frame(
                    $"Step {step}: letters {step}–{2 * step - 1} copied in reverse to {before + 1}–{origin.Count} → {origin.Count} letters",
                    i => i >= from && i < from + step ? "yellow" : i >= before ? "white" : null));
            }

            Pace.Wait(delay);
            show(Frame(
                $"The password, letters {start}–{end}: [bold]{Puzzle01.Password(seed, start, length)}[/]",
                i => i >= start - 1 && i < end ? "aqua" : null));
        });
    }

    private static void ShowPart2(string seed, long start, long length)
    {
        var colour = SeedColourMap(seed);
        var end = start + length - 1;
        AnsiConsole.MarkupLine($"Seed [bold]{seed}[/]. The password now starts at letter {start:N0}: far too far to build the string.");
        AnsiConsole.MarkupLine("A letter appended by step N is a copy of one of letters N…2N−1, and step N only ends around letter N²/2,");
        AnsiConsole.MarkupLine("so following a letter back to where it was copied from roughly takes the square root of its position.");
        AnsiConsole.MarkupLine("[grey]Each row: a password letter's position, then the letter it was copied from, and so on until the seed.[/]\n");

        var chains = Enumerable.Range(0, (int)length).Select(k => Puzzle01.Chain(seed, start + k)).ToList();
        var columns = chains.Max(c => c.Count);
        var rows = new List<string[]>();
        var password = new StringBuilder();
        var plain = new StringBuilder();

        IRenderable Frame(string caption)
        {
            var table = new Table().Border(TableBorder.Rounded).AddColumn("#").AddColumn("position");
            for (var h = 1; h <= columns; h++) table.AddColumn(new TableColumn($"← {h}").RightAligned());
            table.AddColumn("seed");
            foreach (var row in rows) table.AddRow(row.Select(c => new Markup(c)).ToArray());
            return new Rows(table, new Markup($"\nPassword so far: [bold]{password}[/]\n{caption}"));
        }

        Pace.Animate(Frame($"Letters {start:N0}–{end:N0}…"), show =>
        {
            for (var k = 0; k < length; k++)
            {
                var position = start + k;
                var hops = chains[k];
                var row = Enumerable.Repeat("", columns + 3).ToArray();
                row[0] = $"{k + 1}";
                row[1] = $"[yellow]{position}[/]";
                rows.Add(row);
                show(Frame($"Letter {k + 1}: position {position:N0}"));

                for (var h = 0; h < hops.Count; h++)
                {
                    Pace.Wait(220);
                    if (h == 0) row[1] = $"{position}";
                    else row[h + 1] = $"{hops[h - 1].Source}";
                    row[h + 2] = $"[yellow]{hops[h].Source}[/]";
                    show(Frame($"Letter {k + 1}: {hops[h].Position:N0} was appended by step {hops[h].Step:N0}, as a copy of letter {hops[h].Source:N0}"));
                }

                var seedIndex = (int)(hops.Count == 0 ? position : hops[^1].Source) - 1;
                var letter = seed[seedIndex];
                var painted = Palette.Paint(colour[seedIndex], letter.ToString());
                if (hops.Count > 0) row[hops.Count + 1] = $"{hops[^1].Source}";
                row[^1] = $"{painted} [grey]#{seedIndex + 1}[/]";
                password.Append(painted);
                plain.Append(letter);
                Pace.Wait(350);
                show(Frame($"Letter {k + 1} is [bold]{letter}[/]: {hops.Count} copies back to seed letter {seedIndex + 1}"));
            }

            Pace.Wait(350);
            show(Frame($"The password: [bold]{plain}[/]"));
        });
    }

    private static Color[] SeedColourMap(string seed) =>
        Enumerable.Range(0, seed.Length).Select(i => SeedColours[i % SeedColours.Length]).ToArray();

    private static string Text(string seed, List<int> origin, Color[] colour, int width, Func<int, string?> background)
    {
        var text = new StringBuilder();
        for (var i = 0; i < origin.Count; i++)
        {
            if (i > 0 && i % width == 0) text.Append('\n');
            var letter = seed[origin[i]];
            text.Append(background(i) is { } bg
                ? $"[black on {bg}]{letter}[/]"
                : Palette.Paint(colour[origin[i]], letter.ToString()));
        }
        return text.ToString();
    }

    private static int Width()
    {
        try
        {
            return Math.Clamp(Console.WindowWidth - 2, 20, 100);
        }
        catch (IOException)
        {
            return 100;
        }
    }
}
