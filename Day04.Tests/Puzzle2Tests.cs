namespace Day04.Tests;

public class Puzzle2Tests
{
    [Fact]
    public void SolveTest()
    {
        var input = new[]
        {
            "rro??",
            "?g",
            "?g???",
            "??r?????",
            "??g?",
            "??",
            "yy?v?o",
            "???v",
            "b?g??",
            "?y??v?or",
            "????r?o",
            "??",
            "?????",
            "?r??v?r"
        };

        var result = Puzzle02.Solve(input);
        Assert.Equal(16, result);
    }

    // The joined part-1 example, "rgbrgbrgbr?rvo??v???y...", is one barcode, so part 2 scores it once.
    [Fact]
    public void SingleLineMatchesPart1Test()
    {
        var input = new[] { "o??v???y" };
        Assert.Equal(Puzzle01.Solve(input), Puzzle02.Solve(input));
    }
}
