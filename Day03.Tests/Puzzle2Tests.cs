namespace Day03.Tests;

public class Puzzle2Tests
{
    [Fact]
    public void SolveTest()
    {
        var input = new[]
        {
            "#######",
            "#######",
            "#######",
            "#######",
            "#######",
            "#######",
            "#######"
        };

        var result = Puzzle02.Solve(input);
        Assert.Equal(196, result);
    }

    // Part 1 found 1 grid-aligned square here; with rotated squares there are 5.
    [Fact]
    public void FiveSquaresTest()
    {
        var input = new[] { "#.###", ".##.#", "##.##", ".#.#.", ".##.#" };
        Assert.Equal(5, Puzzle02.Solve(input));
    }

    // The example maps: four with one square each, two with six squares each.
    [Theory]
    [InlineData(1, new[] { "#...#", ".....", ".....", ".....", "#...#" })]
    [InlineData(1, new[] { ".#...", "....#", ".....", "#....", "...#." })]
    [InlineData(1, new[] { "..#..", ".....", "#...#", ".....", "..#.." })]
    [InlineData(1, new[] { "....#..", ".......", "#......", ".......", "......#", ".......", "..#...." })]
    [InlineData(6, new[] { "#..#..#", ".......", ".......", "#..#..#", ".......", ".......", "#..#..#" })]
    [InlineData(6, new[] { "..#....", "....#..", ".#....#", "...#...", "#....#.", "..#....", "....#.." })]
    public void ExampleMapsTest(long expected, string[] input)
    {
        Assert.Equal(expected, Puzzle02.Solve(input));
    }

    // Rotated squares include every grid-aligned square, so part 2 can never be lower than part 1.
    [Fact]
    public void AtLeastAsManyAsGridAlignedTest()
    {
        var input = new[] { "#.#.#", ".....", "#.#.#", ".....", "#.#.#" };
        Assert.True(Puzzle02.Solve(input) >= Puzzle01.Solve(input));
    }
}
