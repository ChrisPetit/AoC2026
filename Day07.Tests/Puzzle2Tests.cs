namespace Day07.Tests;

public class Puzzle2Tests
{
    // Two rules putting BH at the same offset from L and from T mean L = T, which no single rule says.
    [Fact]
    public void SameOffsetFromTwoLocationsMakesThemEqualTest()
    {
        string[] input =
        [
            "T is at 100,200",
            "BH is -17,+197 from T",
            "BH is -17,+197 from L",
            "X is +1,+1 from L"
        ];

        Assert.Equal("101,201", Puzzle02.Solve(input));
    }

    // M is the midpoint of A and B; knowing M and B gives A = 2M - B.
    [Fact]
    public void BetweenSolvedForAnEndTest()
    {
        string[] input =
        [
            "M is at 10,10",
            "B is at 14,6",
            "M is between A and B",
            "X is between A and M"
        ];

        Assert.Equal("8,12", Puzzle02.Solve(input));
    }

    // Like the real input: X lies between two locations that no rule describes.
    [Fact]
    public void XBetweenTwoUndescribedLocationsTest()
    {
        string[] input =
        [
            "X is between L and R",
            "BH is -17,+197 from L",
            "BH is -17,+197 from T",
            "T is at 1034,606",
            "W is between R and D",
            "W is at 500,500",
            "D is at 600,400"
        ];

        // L = T = 1034,606; R = 2W - D = 400,600; X = midpoint = 717,603.
        Assert.Equal("717,603", Puzzle02.Solve(input));
    }

    // Nothing pins down X here: only its distance from Y is known.
    [Fact]
    public void UndeterminedXThrowsTest()
    {
        string[] input = ["A is at 1,1", "X is +1,+1 from Y"];
        Assert.Throws<InvalidOperationException>(() => Puzzle02.Solve(input));
    }

    // H is pinned to 0.5,0 (2M = H + Q = 2H + 1), which isn't a whole-number point, so it's left out rather than failing the rest.
    [Fact]
    public void HalfCoordinateLocationIsSkippedTest()
    {
        string[] input = ["A is at 0,0", "M is at 1,0", "M is between H and Q", "Q is +1,+0 from H", "X is at 7,7"];

        var located = Puzzle02.Locate(input);
        Assert.False(located.ContainsKey("H"));
        Assert.Equal("7,7", Puzzle02.Solve(input));
    }

    [Fact]
    public void ContradictionThrowsTest()
    {
        string[] input = ["A is at 1,1", "B is +1,+0 from A", "B is at 5,5"];
        Assert.Throws<InvalidOperationException>(() => Puzzle02.Locate(input));
    }

    // The linear solver must place everything the forward-only part 1 solver does, at the same spot.
    [Fact]
    public void AgreesWithPart1OnTheExampleTest()
    {
        var located = Puzzle02.Locate(Puzzle1Tests.Example);

        foreach (var (name, position) in Puzzle01.Locate(Puzzle1Tests.Example))
            Assert.Equal(position, located[name]);
    }

    // Steps reports what each rule pins down: here L only becomes known once the second BH rule arrives.
    [Fact]
    public void StepsReportWhenEachLocationIsPinnedTest()
    {
        string[] input =
        [
            "BH is -17,+197 from L",
            "T is at 1034,606",
            "BH is -17,+197 from T",
            "X is +1,+1 from L"
        ];

        var steps = Puzzle02.Steps(input).ToList();

        Assert.Equal([1, 2, 3, 4], steps.Select(s => s.RuleNumber));
        Assert.Empty(steps[0].Pinned);
        Assert.Equal(["T"], steps[1].Pinned.Select(p => p.Name));
        Assert.Equal(["BH", "L"], steps[2].Pinned.Select(p => p.Name).Order());
        Assert.Equal(new Puzzle02.Pin("X", 1035, 607, 1), steps[3].Pinned.Single());
    }
}
