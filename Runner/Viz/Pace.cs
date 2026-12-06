using System.Diagnostics;

namespace Runner.Viz;

/// <summary>Animation timing. Any key press skips the remaining delays of the current visualisation.</summary>
public static class Pace
{
    private static bool _skip;

    public static void Reset() => _skip = false;

    public static bool Interactive => !Console.IsInputRedirected && !Console.IsOutputRedirected;

    public static void Wait(int milliseconds)
    {
        if (_skip || milliseconds <= 0 || !Interactive) return;

        var watch = Stopwatch.StartNew();
        while (watch.ElapsedMilliseconds < milliseconds)
        {
            if (Console.KeyAvailable)
            {
                Console.ReadKey(true);
                _skip = true;
                return;
            }

            Thread.Sleep(15);
        }
    }

    public const string SkipHint = "[grey]press any key to skip the animation[/]";
}
