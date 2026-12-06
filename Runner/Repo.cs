namespace Runner;

public enum InputKind { Real, Example }

/// <summary>
/// Reads puzzle input straight from the source tree (DayXX/input or DayXX/example), not from the
/// build output: every day's "input" is copied to the runner's bin folder under the same name.
/// </summary>
public static class Repo
{
    public static string Root { get; } = FindRoot();

    public static string PathFor(int day, InputKind kind) =>
        Path.Combine(Root, $"Day{day:00}", kind == InputKind.Example ? "example" : "input");

    public static string[]? Read(int day, InputKind kind)
    {
        var path = PathFor(day, kind);
        if (!File.Exists(path)) return null;

        var lines = File.ReadAllLines(path);
        return lines.All(string.IsNullOrWhiteSpace) ? null : lines;
    }

    private static string FindRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "AoC2026.sln")))
                return dir.FullName;

        throw new InvalidOperationException("Could not find AoC2026.sln above " + AppContext.BaseDirectory);
    }
}
