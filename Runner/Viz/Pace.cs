using System.Diagnostics;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Runner.Viz;

/// <summary>
/// Animation timing and controls. Every visualisation animates through <see cref="Animate"/>, which
/// adds a status line, and waits with <see cref="Wait"/>. While it runs:
/// + / − change speed, space pauses, → or n steps one frame while paused, Esc skips to the end.
/// </summary>
public static class Pace
{
    // Step by step never advances on its own (infinite factor): each frame waits for → or n.
    private static readonly (string Name, double Factor)[] Levels =
    [
        ("step by step", double.PositiveInfinity), ("very slow", 4), ("slow", 2), ("normal", 1), ("fast", 0.5), ("very fast", 0.25)
    ];

    private const int DefaultLevel = 3;
    private static bool _skip, _paused;
    private static Action? _redraw;

    /// <summary>Index into the speed levels: 0 = step by step, 1 = very slow … 5 = very fast.</summary>
    public static int Level { get; set; } = DefaultLevel;

    public static string Name => Levels[Level].Name;

    public static IReadOnlyList<string> Names => Levels.Select(l => l.Name).ToList();

    public static bool Interactive => !Console.IsInputRedirected && !Console.IsOutputRedirected;

    private static bool Stepping => double.IsPositiveInfinity(Levels[Level].Factor);

    /// <summary>Parses "--speed slow" style values: a level name, or 0 (step by step) to 5 (very fast).</summary>
    public static bool TrySet(string value)
    {
        if (int.TryParse(value, out var n) && n >= 0 && n < Levels.Length)
        {
            Level = n;
            return true;
        }

        if (value.StartsWith("step", StringComparison.OrdinalIgnoreCase))
        {
            Level = 0;
            return true;
        }

        var index = Array.FindIndex(Levels, l => l.Name.Replace(" ", "").Equals(value.Replace(" ", "").Replace("-", ""), StringComparison.OrdinalIgnoreCase));
        if (index < 0) return false;
        Level = index;
        return true;
    }

    public static void Reset()
    {
        _skip = false;
        _paused = false;
    }

    /// <summary>Runs an animation in a live region; call the given update action with each new frame.</summary>
    public static void Animate(IRenderable first, Action<Action<IRenderable>> body)
    {
        var current = first;
        AnsiConsole.Live(Wrap(current)).Start(ctx =>
        {
            _redraw = () => ctx.UpdateTarget(Wrap(current));
            try
            {
                body(frame =>
                {
                    current = frame;
                    ctx.UpdateTarget(Wrap(frame));
                });
            }
            finally
            {
                _redraw = null;
            }

            ctx.UpdateTarget(current); // final frame without the controls line
        });
    }

    /// <summary>Waits <paramref name="milliseconds"/> at normal speed, scaled by the speed level.</summary>
    public static void Wait(int milliseconds)
    {
        if (_skip || milliseconds <= 0 || !Interactive) return;

        // Progress is accumulated in small ticks, so a speed change takes effect mid-wait.
        var progress = 0.0;
        var tick = Stopwatch.StartNew();
        while (progress < 1)
        {
            while (Console.KeyAvailable)
                if (HandleKey(Console.ReadKey(true)) is { } done)
                {
                    if (done) return;
                }

            if (_skip) return;
            Thread.Sleep(15);
            var elapsed = tick.Elapsed.TotalMilliseconds;
            tick.Restart();
            if (!_paused) progress += elapsed / (milliseconds * Levels[Level].Factor);
        }
    }

    /// <summary>Returns true to end the current wait (skip or single step), null to keep waiting.</summary>
    private static bool? HandleKey(ConsoleKeyInfo key)
    {
        switch (key.Key)
        {
            case ConsoleKey.Escape or ConsoleKey.Enter or ConsoleKey.S:
                _skip = true;
                _paused = false;
                return true;
            case ConsoleKey.Spacebar:
                _paused = !_paused;
                break;
            case ConsoleKey.RightArrow or ConsoleKey.N when _paused || Stepping:
                return true;
            case ConsoleKey.OemPlus or ConsoleKey.Add or ConsoleKey.UpArrow:
                Level = Math.Min(Levels.Length - 1, Level + 1);
                break;
            case ConsoleKey.OemMinus or ConsoleKey.Subtract or ConsoleKey.DownArrow:
                Level = Math.Max(0, Level - 1);
                break;
            default:
                if (key.KeyChar is '+' or '=') Level = Math.Min(Levels.Length - 1, Level + 1);
                else if (key.KeyChar is '-' or '_') Level = Math.Max(0, Level - 1);
                else return null;
                break;
        }

        _redraw?.Invoke();
        return null;
    }

    private static IRenderable Wrap(IRenderable frame) => new Rows(frame, new Markup("\n" + Status));

    private static string Status =>
        Stepping
            ? "[grey]speed[/] [bold]step by step[/]  [black on yellow] → or n: next frame [/][grey]   + faster · esc skip[/]"
            : $"[grey]speed[/] [bold]{Name}[/]{(_paused ? "  [black on yellow] paused [/]" : "")}" +
              $"[grey]   + faster · − slower · space {(_paused ? "resume · → next frame" : "pause")} · esc skip[/]";
}
