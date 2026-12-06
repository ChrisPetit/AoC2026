# Advent of Code 2026 Solutions in C# and .NET 11

This solution is an implementation of the Advent of Code 2026 puzzles in C#, organized by day and puzzle part.

## Project Structure
Each **DayXX** folder contains:
- **Puzzle01.cs**: solution for part 1 of that day's puzzle.
- **Puzzle02.cs**: solution for part 2 of that day's puzzle.
- A small Program entry point that reads the `input` file for the corresponding day, calls the appropriate Solve method, and writes the answer to the console.

Each **DayXX.Tests** folder contains xUnit tests that verify the solutions against the examples from the puzzle text.

## Running
Place your puzzle input as `DayXX/input` (it is git-ignored), then:

```sh
dotnet run --project Day01
dotnet test
```

## Runner

`Runner` is a menu for every solved puzzle, with terminal visualisations:

```sh
dotnet run --project Runner                    # interactive menu
dotnet run --project Runner -- all             # every solved part, with timings
dotnet run --project Runner -- 6 2             # day 6 part 2
dotnet run --project Runner -- 6 2 --viz       # visualise it
dotnet run --project Runner -- 6 1 --viz --example   # on the puzzle example (DayXX/example)
```

New days show up automatically: `Runner.csproj` references every `DayXX` project by wildcard, and a
part is listed once its `Solve` is no longer a stub (`throw new NotImplementedException()`).
Visualisations live in `Runner/Viz/DayXXVisualization.cs` (implement `IVisualization`; found by reflection).
Animation speed: pick it in the menu ("Animation speed"), pass `--speed very-slow|slow|normal|fast|very-fast`
(or 1–5), or change it while an animation runs: `+` / `−` speed, `space` pause, `→` / `n` next frame
while paused, `Esc` skip to the end.
