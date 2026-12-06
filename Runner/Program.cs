using Runner;
using Runner.Viz;
using Spectre.Console;

// Usage:
//   dotnet run --project Runner                   interactive menu
//   dotnet run --project Runner -- all            every solved part, real input
//   dotnet run --project Runner -- 6              both parts of day 6
//   dotnet run --project Runner -- 6 2            day 6 part 2
//   dotnet run --project Runner -- 6 2 --viz      visualise day 6 part 2
//   add --example to use DayXX/example instead of DayXX/input

//   --speed <step|very-slow|slow|normal|fast|very-fast|0-5> sets the animation speed (default normal)

var speedAt = Array.IndexOf(args, "--speed");
if (speedAt >= 0)
{
    if (speedAt + 1 >= args.Length || !Pace.TrySet(args[speedAt + 1]))
    {
        AnsiConsole.MarkupLine($"[red]--speed takes one of: {string.Join(", ", Pace.Names)}, or 0–5.[/]");
        return 1;
    }

    args = args.Where((_, i) => i != speedAt && i != speedAt + 1).ToArray();
}

var days = Catalog.Discover();
if (args.Length == 0 && Pace.Interactive)
{
    Menu.Run(days);
    return 0;
}

var kind = args.Contains("--example") ? InputKind.Example : InputKind.Real;
var visualise = args.Contains("--viz");
var positional = args.Where(a => !a.StartsWith("--")).ToArray();

if (positional is ["all"] or [])
{
    Menu.ShowResults(days.SelectMany(d => d.Implemented.Select(p => (d, p))), kind);
    return 0;
}

if (positional is ["list"])
{
    foreach (var d in days) AnsiConsole.MarkupLine(Menu.Label(d));
    return 0;
}

if (!int.TryParse(positional[0], out var number) || days.FirstOrDefault(d => d.Number == number) is not { } day)
{
    AnsiConsole.MarkupLine($"[red]No solved day {Markup.Escape(positional[0])}.[/] Solved: {string.Join(", ", days.Select(d => d.Number))}");
    return 1;
}

var parts = positional.Length > 1 && int.TryParse(positional[1], out var p) ? day.Implemented.Where(x => x.Number == p) : day.Implemented;
if (visualise)
{
    foreach (var part in parts) Menu.Visualise(day, part.Number, kind);
    return 0;
}

Menu.ShowResults(parts.Select(x => (day, x)), kind);
return 0;
