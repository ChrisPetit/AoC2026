using System.Diagnostics;
using System.Reflection;

namespace Runner;

public sealed record RunResult(string? Answer, TimeSpan Elapsed, string? Error);

public static class Solver
{
    public static RunResult Run(Part part, string[] input)
    {
        var watch = Stopwatch.StartNew();
        try
        {
            var answer = part.Solve!.Invoke(null, [input]);
            return new RunResult(answer?.ToString(), watch.Elapsed, null);
        }
        catch (TargetInvocationException e) when (e.InnerException is not null)
        {
            return new RunResult(null, watch.Elapsed, $"{e.InnerException.GetType().Name}: {e.InnerException.Message}");
        }
    }

    public static string Format(TimeSpan t) =>
        t.TotalMilliseconds < 1 ? $"{t.TotalMicroseconds:0} µs"
        : t.TotalSeconds < 1 ? $"{t.TotalMilliseconds:0.0} ms"
        : $"{t.TotalSeconds:0.00} s";
}
