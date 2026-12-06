namespace Day06.Tests;

public class Puzzle2Tests
{
    private static readonly (long X, long Y)[] ExampleTargets = [(11, 20), (10, 22), (12, 20)];

    [Fact]
    public void SolveTest()
    {
        Assert.Equal("12,22", Puzzle02.Solve(Puzzle1Tests.Example, ExampleTargets, 7));
    }

    [Theory]
    [InlineData("11,20", 1)]
    [InlineData("10,22", 2)]
    [InlineData("12,20", 3)]
    [InlineData("11,21", 6)]
    public void AnchorsAndMiddleLandWhereExpected(string expected, long id)
    {
        // From the example map, light 1 -> 3 is one step down and lands one step right,
        // so this layout is a mirror along the diagonal: 6 (right of 1) goes one step down.
        Assert.Equal(expected, Puzzle02.Solve(Puzzle1Tests.Example, ExampleTargets, id));
    }

    [Fact]
    public void LayoutMatchesExampleShape()
    {
        var layout = Puzzle02.Layout(Puzzle01.ParseGraph(Puzzle1Tests.Example));
        Assert.Equal(9, layout.Count);
        Assert.Equal((1L, 1L), layout[6]); // middle stays in the middle whatever the orientation
    }
}
