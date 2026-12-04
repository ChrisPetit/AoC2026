namespace Day04.Tests;

public class Puzzle1Tests
{
    [Fact]
    public void SolveTest()
    {
        var input = new[]
        {
            "rgbrgbrgbr",
            "?rv",
            "o??v???y",
            "??bg?v??",
            "??b?????",
            "???"
        };

        var result = Puzzle01.Solve(input);
        Assert.Equal(16, result);
    }

    [Theory]
    [InlineData(3, "rgbrgbrgbr")]
    [InlineData(2, "?rv")]
    [InlineData(5, "o??v???y")]
    [InlineData(4, "??bg?v??")]
    [InlineData(1, "??b?????")]
    [InlineData(1, "???")]
    public void SingleBarcodeTest(long expected, string barcode)
    {
        Assert.Equal(expected, Puzzle01.Solve([barcode]));
    }
}
