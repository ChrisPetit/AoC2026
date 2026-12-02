namespace Day02.Tests;

public class Puzzle2Tests
{
    [Theory]
    [InlineData("rybryb", 32)]
    [InlineData("vrvbvg", 33)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    public void SolveTest(string program, long expected)
    {
        var input = new[] { program };

        var result = Puzzle02.Solve(input);
        Assert.Equal(expected, result);
    }
}
