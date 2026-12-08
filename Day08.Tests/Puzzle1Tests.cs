namespace Day08.Tests;

public class Puzzle1Tests
{
    private static readonly string[] Example = ["Seed: abcde", "Password start: 60", "Password length: 8"];

    private const string AfterStep11 = "abcdeacbedccaedebcaecdebcaaccdebcdeaccdebbedeaccdeacbedeaccdceacbedeacc";

    [Fact]
    public void SolveTest()
    {
        Assert.Equal("dceacbed", Puzzle01.Solve(Example));
    }

    // Every letter of the example's step-11 string matches, seed included.
    [Fact]
    public void MatchesExampleStringTest()
    {
        Assert.Equal(AfterStep11, Puzzle01.Password("abcde", 1, AfterStep11.Length));
    }

    // Far positions are resolved by following copies back, without building the string.
    [Fact]
    public void FarPositionMatchesBruteForceTest()
    {
        var text = new System.Text.StringBuilder("abcde");
        for (var n = 1; text.Length < 200_000; n++)
            for (var i = 2 * n - 2; i >= n - 1; i--)
                text.Append(text[i]);

        Assert.Equal(text.ToString(150_000, 20), Puzzle01.Password("abcde", 150_001, 20));
    }

    // Position 60 is the last letter step 10 appended: a copy of position 10, which step 3 copied
    // from position 4 — seed letter 'd'.
    [Fact]
    public void ChainFollowsCopiesBackToSeedTest()
    {
        Assert.Equal(
            [new Puzzle01.Hop(60, 10, 10), new Puzzle01.Hop(10, 3, 4)],
            Puzzle01.Chain("abcde", 60));
        Assert.Equal('d', AfterStep11[59]);
        Assert.Empty(Puzzle01.Chain("abcde", 5));
    }
}
