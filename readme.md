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

`Runner` is a terminal app for running and exploring the solved puzzles. It lists every solved day,
runs either part on your input or on the puzzle example, shows answers with timings, and has a
visualisation for each day that shows *how* the solution works, step by step.

It uses [Spectre.Console](https://spectreconsole.net) for the menus and graphics, so run it in a
terminal with colour support (and ideally at least 120×40 characters).

### Interactive menu

```sh
dotnet run --project Runner
```

1. Pick a day (each shows which parts are solved and whether it has a visualisation).
2. Pick an action: run part 1, part 2 or both, or visualise a part.
3. Use the menu items to switch between **your puzzle input** (`DayXX/input`) and the **puzzle example**
   (`DayXX/example`), or to change the **animation speed**. Choose "Run every solved part" for a table
   of all answers.

### Command line

| Command | What it does |
|---|---|
| `dotnet run --project Runner -- all` | every solved part, with answers and timings |
| `dotnet run --project Runner -- list` | the solved days |
| `dotnet run --project Runner -- 6` | both parts of day 6 |
| `dotnet run --project Runner -- 6 2` | day 6 part 2 |
| `dotnet run --project Runner -- 6 2 --viz` | visualise day 6 part 2 |
| `... --example` | use `DayXX/example` instead of `DayXX/input` |
| `... --speed slow` | animation speed: `step`, `very-slow`, `slow`, `normal`, `fast`, `very-fast`, or `0`–`5` |

### Visualisation controls

While an animation is running, a status line under it shows the current speed and these keys:

| Key | Action |
|---|---|
| `+` or `↑` | faster |
| `−` or `↓` | slower |
| `Space` | pause / resume |
| `→` or `n` | next frame (while paused, or in step-by-step mode) |
| `Esc` or `Enter` | skip to the end |

Speed changes take effect immediately, even in the middle of a pause between frames. The speeds scale
every pause: *very slow* waits 4× as long as *normal*, *very fast* a quarter as long. *Step by step*
never moves on by itself: each frame waits for `→` or `n`. The speed lasts for the current Runner
session; set it with the menu, `--speed`, or the keys above (`−` from *very slow* goes to step by step).

To understand a puzzle, start on the example step by step:
`dotnet run --project Runner -- 6 1 --viz --example --speed step`.

Animations need an interactive terminal. If output is redirected (piped, or some IDE run consoles),
the frames are printed one after another without pauses.

### What each visualisation shows

| Day | Part 1 | Part 2 |
|---|---|---|
| 01 | every ID in the range coloured by how often it occurs; the three most common, with a warning if ties decide the pick | the same, for the three least common |
| 02 | the robot hopping along the repeating r o y g b v waypoints in program order | the greedy reorder: what's left to run and why each pick is the furthest; both parts' hop lengths compared |
| 03 | each grid-aligned square drawn on the map; trees coloured by how many squares use them; squares by size | the same for squares at any angle; straight vs tilted squares |
| 04 | each barcode folded into rows: why shorter lengths fail (first clash), the fold that works, the instruction list | the whole input as one barcode, folded the same way |
| 05 | values found press by press: repeats, and one button sequence for each new value | a 100×100 map of 0–9999 filling in by fewest presses; the hardest value to reach |
| 06 | the outer ring of lights peeled off step by step until the middle is left | the grid as laid out next to the oriented grid, with lights 1, 2, 3 and the target highlighted |
| 07 | every location the forward passes can place, then SHOVEL's own chain of rules followed step by step like the puzzle's walkthrough | rules added to the linear system one at a time; locations light up as they get pinned down (teal: part 1 reaches them too, violet: only by combining rules) until X |
| 08 | the string growing step by step like the puzzle's diagram: the letters each step copies and where they land reversed, until the password fits | each password letter followed back copy by copy (each hop roughly a square root) until it lands in the seed |
| 09 | rounds of deduction filling in the damaged traces, each tile coloured by the round it was settled in (traces drawn for the examples, a map for the real board) | the single-loop rules settling every tile, with how many connections each round's no-small-loops rule ruled out; then the finished loop coloured from start to end |

### Adding a new day

- **New days appear automatically.** `Runner.csproj` references every `DayXX` project through a wildcard
  (`..\Day??\Day??.csproj`), so scaffolding a day is enough.
- **A part is listed once it's solved:** while `Solve` is still the stub
  `throw new NotImplementedException()` (or the older `return 0;`), the Runner hides it.
- **Example input:** put the puzzle example in `DayXX/example`. It's committed; only `input` is git-ignored.
- **Visualisation:** add `Runner/Viz/DayXXVisualization.cs` implementing `IVisualization`; it's found by
  reflection, nothing to register. Animate with `Pace.Animate(firstFrame, show => { ... show(frame); Pace.Wait(ms); })`,
  where `ms` is the delay at normal speed. The speed setting and keys then work automatically.
