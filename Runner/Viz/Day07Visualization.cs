using Spectre.Console;
using Spectre.Console.Rendering;

namespace Runner.Viz;

/// <summary>
/// Part 1: every location the forward passes can place, dimmed, then SHOVEL's own chain of rules traced
/// step by step like the puzzle's walkthrough.
/// Part 2: the rules added to the linear system one at a time; a location lights up the moment the rules
/// so far pin it to one point, coloured by whether part 1's forward method could also reach it.
/// </summary>
public sealed class Day07Visualization : IVisualization
{
    private static readonly Color Chain = Color.Aqua;
    private static readonly Color Current = Color.Yellow;
    private static readonly Color Reachable = new(33, 145, 140);
    private static readonly Color CombinedOnly = Palette.Rainbow('v');
    private static readonly Color Fresh = Color.White;

    public int Day => 7;

    public string Describe(int part) => part == 1
        ? "SHOVEL's chain of rules, followed step by step from the fixed points"
        : "adding rules to the system one by one until X is pinned down";

    public void Show(int part, string[] input, InputKind kind)
    {
        if (part == 1) ShowPart1(input);
        else ShowPart2(input);
    }

    private static void ShowPart1(string[] input)
    {
        var trace = Day07.Puzzle01.Trace(input);
        var placed = trace.ToDictionary(p => p.Name);
        var names = Names(input);

        if (!placed.ContainsKey("SHOVEL"))
        {
            AnsiConsole.MarkupLine("[red]The forward passes never reach the SHOVEL.[/]");
            return;
        }

        // Only the locations SHOVEL actually depends on, in the order they were placed.
        var needed = new HashSet<string>();
        var stack = new Stack<string>(["SHOVEL"]);
        while (stack.TryPop(out var name))
            if (needed.Add(name))
                foreach (var dependency in placed[name].Inputs)
                    stack.Push(dependency);
        var chain = trace.Where(p => needed.Contains(p.Name)).ToList();

        var fixedPoints = trace.Count(p => p.Inputs.Length == 0);
        AnsiConsole.MarkupLine($"{input.Count(l => l.Length > 0)} instructions name {names.Count} locations. Starting from the {fixedPoints} fixed ones (\"is at\"),");
        AnsiConsole.MarkupLine($"repeatedly applying every rule whose inputs are known places {trace.Count} of them in {trace.Max(p => p.Pass)} passes [grey](dim)[/].");
        AnsiConsole.MarkupLine($"The SHOVEL needs only [aqua]{chain.Count}[/] of those: its own rule, the rules for its inputs, and so on.");
        AnsiConsole.MarkupLine($"[grey]Map: x grows to the right, y grows downward.[/]\n");

        var map = new Map(trace.Select(p => ((double)p.X, (double)p.Y)));
        var colours = new Dictionary<string, Color>();
        foreach (var p in trace) colours[p.Name] = Palette.Dim;

        var log = new List<string>();
        IRenderable Frame(string caption) => new Rows(
            map.Render(trace.Select(p => ((double)p.X, (double)p.Y, colours[p.Name]))),
            new Markup("\n" + string.Join("\n", log.TakeLast(8)) + "\n\n" + caption));

        var delay = chain.Count <= 15 ? 1000 : Math.Max(150, 12000 / chain.Count);
        Pace.Animate(Frame($"{trace.Count} locations placed; following the SHOVEL's chain…"), show =>
        {
            Day07.Puzzle01.Placement? previous = null;
            for (var i = 0; i < chain.Count; i++)
            {
                Pace.Wait(delay);
                var step = chain[i];
                if (previous is not null) colours[previous.Name] = Chain;
                colours[step.Name] = Current;
                previous = step;

                var from = step.Inputs.Length == 0
                    ? ""
                    : " [grey](" + string.Join(", ", step.Inputs.Select(n => $"{n} at {placed[n].X},{placed[n].Y}")) + ")[/]";
                log.Add(step.Inputs.Length == 0
                    ? Markup.Escape(step.Instruction)
                    : $"{Markup.Escape(step.Instruction)}{from} → [{Palette.Hex(step.Name == "SHOVEL" ? Color.Yellow : Chain)}]{step.X},{step.Y}[/]");
                show(Frame($"Step {i + 1} of {chain.Count}: [yellow]{step.Name}[/] placed (pass {step.Pass})"));
            }

            var shovel = placed["SHOVEL"];
            show(Frame($"The SHOVEL is at [bold black on yellow] {shovel.X},{shovel.Y} [/]"));
        });
    }

    private static void ShowPart2(string[] input)
    {
        var steps = Day07.Puzzle02.Steps(input).ToList();
        var reachable = Day07.Puzzle01.Locate(input).Keys.ToHashSet();
        var pins = steps.SelectMany(s => s.Pinned).ToList();
        var xStep = steps.FirstOrDefault(s => s.Pinned.Any(p => p.Name == "X"));

        AnsiConsole.MarkupLine("Each rule is an equation, the same for x and y:");
        AnsiConsole.MarkupLine("  [grey]N is at x,y[/] → N = (x,y)   [grey]N is dx,dy from F[/] → N − F = (dx,dy)   [grey]N is between A and B[/] → 2N − A − B = 0");
        AnsiConsole.MarkupLine("The rules are added to the system one at a time (Gaussian elimination). A location lights up the moment");
        AnsiConsole.MarkupLine("the rules so far leave it exactly one possible position. Combining rules finds locations no single rule reaches:");
        AnsiConsole.MarkupLine("[grey]e.g. \"BH is -17,+197 from TPFFCN\" and \"BH is -17,+197 from CHDVH\" together mean CHDVH = TPFFCN.[/]");
        AnsiConsole.MarkupLine($"{Palette.Paint(Reachable, "■")} part 1's forward passes reach it too   {Palette.Paint(CombinedOnly, "■")} only found by combining rules   " +
                               $"{Palette.Paint(Fresh, "■")} just pinned   {Palette.Paint(Current, "■")} X");
        AnsiConsole.MarkupLine("[grey]Map: x grows to the right, y grows downward.[/]\n");

        if (pins.Count == 0)
        {
            AnsiConsole.MarkupLine("[red]These rules don't pin down any location.[/]");
            return;
        }

        var map = new Map(pins.Select(Position));
        var shown = new List<(double X, double Y, string Name, bool Fresh)>();
        Color ColourOf(string name, bool fresh) =>
            name == "X" ? Current : fresh ? Fresh : reachable.Contains(name) ? Reachable : CombinedOnly;

        int combined = 0, direct = 0;
        IRenderable Frame(string caption) => new Rows(
            map.Render(shown.Select(p => (p.X, p.Y, ColourOf(p.Name, p.Fresh)))),
            new Markup($"\n{caption}\npinned {shown.Count}: {Palette.Paint(Reachable, direct.ToString())} part 1 reaches too, " +
                       $"{Palette.Paint(CombinedOnly, combined.ToString())} only by combining rules"));

        // About 60 frames, but always stop on the rule that pins X.
        var batch = Math.Max(1, steps.Count / 60);
        Pace.Animate(Frame($"rules 0 of {steps.Count}"), show =>
        {
            var pending = new List<Day07.Puzzle02.Pin>();
            for (var i = 0; i < steps.Count; i++)
            {
                pending.AddRange(steps[i].Pinned);
                var isX = steps[i] == xStep;
                if (!isX && (i + 1) % batch != 0 && i != steps.Count - 1) continue;

                for (var j = 0; j < shown.Count; j++) shown[j] = shown[j] with { Fresh = false };
                foreach (var pin in pending)
                {
                    var (x, y) = Position(pin);
                    shown.Add((x, y, pin.Name, true));
                    if (reachable.Contains(pin.Name)) direct++;
                    else combined++;
                }

                pending.Clear();
                var latest = $"[grey]latest: {Markup.Escape(steps[i].Instruction)}[/]";
                if (isX)
                {
                    var x = steps[i].Pinned.Single(p => p.Name == "X");
                    show(Frame($"rules {i + 1} of {steps.Count} · [bold black on yellow] X pinned [/] at {Format(x)} by rule #{steps[i].RuleNumber}: " +
                               $"[yellow]{Markup.Escape(steps[i].Instruction)}[/]"));
                    Pace.Wait(3000);
                }
                else
                {
                    show(Frame($"rules {i + 1} of {steps.Count} · {latest}"));
                    Pace.Wait(180);
                }
            }

            for (var j = 0; j < shown.Count; j++) shown[j] = shown[j] with { Fresh = false };
            show(Frame(xStep is null
                ? $"all {steps.Count} rules added · [red]X is never pinned down[/]"
                : $"all {steps.Count} rules added · X is at [bold black on yellow] {Format(xStep.Pinned.Single(p => p.Name == "X"))} [/]"));
        });

        var names = Names(input);
        AnsiConsole.MarkupLine($"\n{pins.Count} of {names.Count} locations end up pinned down; part 1's forward passes reach {reachable.Count}.");
        var halves = pins.Count(p => !p.IsWhole);
        if (halves > 0) AnsiConsole.MarkupLine($"[grey]{halves} of them sit on a half-coordinate (e.g. {pins.First(p => !p.IsWhole).Name} at {Format(pins.First(p => !p.IsWhole))}).[/]");
        if (xStep is not null)
            AnsiConsole.MarkupLine($"X only became fixed at rule {xStep.RuleNumber} of {steps.Count}: until then, the rules didn't pin it down to one point.");
    }

    private static (double X, double Y) Position(Day07.Puzzle02.Pin p) => ((double)p.X / p.Denominator, (double)p.Y / p.Denominator);

    private static string Format(Day07.Puzzle02.Pin p) => p.IsWhole
        ? $"{p.X / p.Denominator},{p.Y / p.Denominator}"
        : $"{Position(p).X:0.#},{Position(p).Y:0.#}";

    private static HashSet<string> Names(string[] input) =>
        input.SelectMany(line => line.Split(' ', ','))
            .Where(word => word.Length > 0 && word.All(char.IsAsciiLetterUpper))
            .ToHashSet();

    /// <summary>Scales the coordinates of a set of points onto a pixel grid that fits the terminal.</summary>
    private sealed class Map
    {
        private readonly double _minX, _minY, _scale;
        private readonly int _width, _height;

        public Map(IEnumerable<(double X, double Y)> points)
        {
            var list = points.ToList();
            _minX = list.Min(p => p.X);
            _minY = list.Min(p => p.Y);
            var spanX = Math.Max(1, list.Max(p => p.X) - _minX);
            var spanY = Math.Max(1, list.Max(p => p.Y) - _minY);

            var maxWidth = Math.Clamp(AnsiConsole.Profile.Width - 2, 40, 160);
            var maxHeight = 2 * Math.Clamp(AnsiConsole.Profile.Height - 22, 8, 40); // two pixels per text row
            _scale = Math.Max(spanX / (maxWidth - 1), spanY / (maxHeight - 1));
            _width = Pixel(spanX) + 1;
            _height = Pixel(spanY) + 1;
        }

        // Same rounding for the size and for each point, so the furthest point lands on the last pixel.
        private int Pixel(double offset) => (int)Math.Round(offset / _scale);

        public IRenderable Render(IEnumerable<(double X, double Y, Color Colour)> points)
        {
            var pixels = new Color?[_width, _height];
            foreach (var (x, y, colour) in points)
                pixels[Pixel(x - _minX), Pixel(y - _minY)] = colour;
            return Pixels.Render(pixels);
        }
    }
}
