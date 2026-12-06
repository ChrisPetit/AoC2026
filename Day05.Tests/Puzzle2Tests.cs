namespace Day05.Tests;

public class Puzzle2Tests
{
    [Fact]
    public void SolveTest()
    {
        var result = Puzzle02.Solve(["[9] [*9] [/2] [1->9] [oct] [bksp]"]);
        Assert.Equal(35332647, result);
    }

    [Fact]
    public void PressThatWouldExceedFourDigitsDoesNothing()
    {
        // [4096] only works from 0 (appending would exceed four digits); [*2] gives 8192,
        // and [*2] at 8192 is refused. Reachable: 0, 4096, 8192.
        var result = Puzzle02.Solve(["[4096] [*2]"]);
        Assert.Equal(12288, result);
    }
}
