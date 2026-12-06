using Runner.Viz;
using Spectre.Console;

namespace Runner;

public static class Menu
{
    private sealed record Choice(string Label, Func<bool> Act);

    public static void Run(List<PuzzleDay> days)
    {
        var kind = InputKind.Real;
        while (true)
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(new Rule("[yellow]Advent of Code 2026[/]").LeftJustified());
            AnsiConsole.MarkupLine($"[grey]Input:[/] {(kind == InputKind.Real ? "your puzzle input" : "puzzle examples")}\n");

            var choices = days.Select(d => new Choice(Label(d), () => { kind = DayMenu(d, kind); return true; })).ToList();
            choices.Add(new Choice("[green]Run every solved part[/]", () =>
            {
                ShowResults(days.SelectMany(d => d.Implemented.Select(p => (d, p))), kind);
                Pause();
                return true;
            }));
            var k = kind;
            choices.Add(new Choice(
                $"[blue]Switch to {(kind == InputKind.Real ? "puzzle examples" : "your puzzle input")}[/]",
                () => { kind = k == InputKind.Real ? InputKind.Example : InputKind.Real; return true; }));
            choices.Add(new Choice($"[blue]Animation speed: {Pace.Name}[/]", () => { ChooseSpeed(); return true; }));
            choices.Add(new Choice("[grey]Quit[/]", () => false));

            var pick = AnsiConsole.Prompt(new SelectionPrompt<Choice>()
                .Title("Pick a day")
                .PageSize(20)
                .UseConverter(c => c.Label)
                .AddChoices(choices));
            if (!pick.Act()) return;
        }
    }

    public static string Label(PuzzleDay d)
    {
        var parts = string.Join(" ", d.Parts.Select(p => p.Implemented ? $"[green]part {p.Number} ✓[/]" : $"[grey]part {p.Number} ·[/]"));
        var viz = d.Visualization is null ? "" : "  [aqua]◆ visualisation[/]";
        return $"Day {d.Number:00}   {parts}{viz}";
    }

    private static InputKind DayMenu(PuzzleDay day, InputKind kind)
    {
        while (true)
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(new Rule($"[yellow]Day {day.Number:00}[/]").LeftJustified());
            AnsiConsole.MarkupLine($"[grey]Input:[/] {Markup.Escape(Repo.PathFor(day.Number, kind))}{(Repo.Read(day.Number, kind) is null ? " [red](missing or empty)[/]" : "")}\n");

            var k = kind;
            var choices = new List<Choice>();
            foreach (var part in day.Implemented)
                choices.Add(new Choice($"Run part {part.Number}", () => { ShowResults([(day, part)], k); Pause(); return true; }));
            if (day.Implemented.Count() > 1)
                choices.Add(new Choice("Run both parts", () => { ShowResults(day.Implemented.Select(p => (day, p)), k); Pause(); return true; }));

            if (day.Visualization is { } viz)
            {
                foreach (var part in day.Implemented)
                    choices.Add(new Choice($"[aqua]Visualise part {part.Number}[/] [grey]· {Markup.Escape(viz.Describe(part.Number))}[/]",
                        () => { Visualise(day, part.Number, k); Pause(); return true; }));
            }

            var current = kind;
            choices.Add(new Choice($"[blue]Switch to {(kind == InputKind.Real ? "puzzle example" : "your puzzle input")}[/]",
                () => { current = current == InputKind.Real ? InputKind.Example : InputKind.Real; return true; }));
            choices.Add(new Choice($"[blue]Animation speed: {Pace.Name}[/]", () => { ChooseSpeed(); return true; }));
            choices.Add(new Choice("[grey]Back[/]", () => false));

            var pick = AnsiConsole.Prompt(new SelectionPrompt<Choice>().PageSize(20).UseConverter(c => c.Label).AddChoices(choices));
            var stay = pick.Act();
            kind = current;
            if (!stay) return kind;
        }
    }

    public static void ShowResults(IEnumerable<(PuzzleDay Day, Part Part)> runs, InputKind kind)
    {
        var table = new Table().Border(TableBorder.Rounded)
            .AddColumn("Day").AddColumn("Part").AddColumn("Answer").AddColumn(new TableColumn("Time").RightAligned());

        foreach (var (day, part) in runs)
        {
            var input = Repo.Read(day.Number, kind);
            if (input is null)
            {
                table.AddRow($"{day.Number:00}", $"{part.Number}", $"[grey]no {(kind == InputKind.Real ? "input" : "example")} file[/]", "");
                continue;
            }

            var result = Solver.Run(part, input);
            var answer = result.Error is null
                ? $"[bold green]{Markup.Escape(result.Answer ?? "(null)")}[/]"
                : $"[red]{Markup.Escape(result.Error)}[/]";
            table.AddRow($"{day.Number:00}", $"{part.Number}", answer, Solver.Format(result.Elapsed));
        }

        AnsiConsole.Write(table);
    }

    public static void Visualise(PuzzleDay day, int part, InputKind kind)
    {
        if (day.Visualization is not { } viz)
        {
            AnsiConsole.MarkupLine($"[grey]Day {day.Number} has no visualisation yet.[/]");
            return;
        }

        var input = Repo.Read(day.Number, kind);
        if (input is null)
        {
            AnsiConsole.MarkupLine($"[red]No input at {Markup.Escape(Repo.PathFor(day.Number, kind))}[/]");
            return;
        }

        if (!Pace.Interactive)
            AnsiConsole.MarkupLine("[grey]Output or input is redirected, so frames are printed one after another without pauses. Run in a terminal to animate.[/]");
        else
            AnsiConsole.Clear();
        AnsiConsole.Write(new Rule($"[yellow]Day {day.Number:00} · part {part}[/] [grey]· {Markup.Escape(viz.Describe(part))}[/]").LeftJustified());
        Pace.Reset();
        try
        {
            viz.Show(part, input, kind);
        }
        catch (Exception e)
        {
            AnsiConsole.WriteException(e, ExceptionFormats.ShortenEverything);
        }
    }

    private static void ChooseSpeed()
    {
        var names = Pace.Names;
        var pick = AnsiConsole.Prompt(new SelectionPrompt<string>()
            .Title($"Animation speed [grey](now {Pace.Name}; also + / − while an animation runs)[/]")
            .AddChoices(names));
        Pace.Level = names.ToList().IndexOf(pick);
    }

    private static void Pause()
    {
        if (!Pace.Interactive) return;
        AnsiConsole.MarkupLine("\n[grey]Press any key to go back[/]");
        Console.ReadKey(true);
    }
}
