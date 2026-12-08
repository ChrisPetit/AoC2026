namespace Day08.Tests;

public class Puzzle2Tests
{
    [Fact]
    public void SolveTest()
    {
        Assert.Equal("edebcaac", Puzzle02.Solve(["Seed: abcde", "Password start: 60", "Password length: 8"]));
    }
}
