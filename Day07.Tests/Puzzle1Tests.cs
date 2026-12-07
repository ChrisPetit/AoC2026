namespace Day07.Tests;

public class Puzzle1Tests
{
    public static readonly string[] Example =
    [
        "A is at 10606,13707",
        "B is +17,-161 from A",
        "C is -91,+60 from D",
        "E is at 10379,13888",
        "G is +0,-0 from H",
        "SHOVEL is between F and C",
        "F is at 9960,13817",
        "D is between E and B"
    ];

    [Fact]
    public void SolveTest()
    {
        Assert.Equal("10185,13797", Puzzle01.Solve(Example));
    }

    // The walkthrough's intermediate locations.
    [Theory]
    [InlineData("B", 10623, 13546)]
    [InlineData("D", 10501, 13717)]
    [InlineData("C", 10410, 13777)]
    public void IntermediateLocationsTest(string name, long x, long y)
    {
        Assert.Equal((x, y), Puzzle01.Locate(Example)[name]);
    }

    // G and H only refer to each other and are never needed, so they stay unknown.
    [Fact]
    public void UnrelatedCycleIsIgnoredTest()
    {
        var known = Puzzle01.Locate(Example);
        Assert.False(known.ContainsKey("G"));
        Assert.False(known.ContainsKey("H"));
    }

    // A location can be described more than once; whichever rule becomes usable first places it.
    [Fact]
    public void LocationWithTwoRulesTest()
    {
        string[] input =
        [
            "SHOVEL is +1,+1 from X",
            "X is between Y and Z",
            "X is -2,+0 from W",
            "W is at 10,20"
        ];

        Assert.Equal("9,21", Puzzle01.Solve(input));
    }

    // Trace records which rule placed each location and in which pass, for the visualisation.
    [Fact]
    public void TraceRecordsRuleAndPassTest()
    {
        var trace = Puzzle01.Trace(Example);

        Assert.Equal(["A", "B", "E", "F", "D", "C", "SHOVEL"], trace.Select(p => p.Name));

        var d = trace.Single(p => p.Name == "D");
        Assert.Equal("D is between E and B", d.Instruction);
        Assert.Equal(["E", "B"], d.Inputs);
        Assert.Equal(1, d.Pass);
        Assert.Equal(2, trace.Single(p => p.Name == "SHOVEL").Pass);
    }
}
