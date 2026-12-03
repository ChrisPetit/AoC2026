namespace Day03.Tests;

public class Puzzle1Tests
{
    [Fact]
    public void SolveTest()
    {
        var input = new[]
        {
            "#####",
            "#####",
            "#####",
            "#####",
            "#####"
        };

        var result = Puzzle01.Solve(input);
        Assert.Equal(30, result);
    }

    // "This map contains 5 squares (four small and one large)."
    [Fact]
    public void FourSmallAndOneLargeTest()
    {
        var input = new[]
        {
            "#.#.#",
            ".....",
            "#.#.#",
            ".....",
            "#.#.#"
        };

        Assert.Equal(5, Puzzle01.Solve(input));
    }

    // The small example maps: four with one square each, four with two squares each.
    [Theory]
    [InlineData(1, new[] { "#...#", ".....", ".....", ".....", "#...#" })]
    [InlineData(1, new[] { ".#..#", ".....", ".....", ".#..#", "....." })]
    [InlineData(1, new[] { ".....", ".....", ".##..", ".##..", "....." })]
    [InlineData(1, new[] { "#.###", ".##.#", "##.##", ".#.#.", ".##.#" })]
    [InlineData(2, new[] { "#..#", ".##.", ".##.", "#..#" })]
    [InlineData(2, new[] { "#...#", ".....", "..#.#", ".....", "#.#.#" })]
    [InlineData(2, new[] { "#...#..", ".......", "..#...#", ".......", "#...#..", ".......", "..#...#" })]
    [InlineData(2, new[] { ".##..", ".##.#", ".....", "#.##.", "..##." })]
    public void SmallMapsTest(long expected, string[] input)
    {
        Assert.Equal(expected, Puzzle01.Solve(input));
    }
}
