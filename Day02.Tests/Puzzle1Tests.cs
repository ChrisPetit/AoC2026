namespace Day02.Tests;

public class Puzzle1Tests
{
    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void SolveTest(string program, long expected)
    {
        var input = new[] { program };

        var result = Puzzle01.Solve(input);
        Assert.Equal(expected, result);
    }
}
