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
