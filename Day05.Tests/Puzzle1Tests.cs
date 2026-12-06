using System.Numerics;

namespace Day05.Tests;

public class Puzzle1Tests
{
    private static readonly string[] Example = ["[9] [*9] [/2] [1->9] [oct] [bksp]"];

    [Fact]
    public void SolveTest()
    {
        Assert.Equal(4268, Puzzle01.Solve(Example));
    }

    [Fact]
    public void ReachableValuesMatchExample()
    {
        BigInteger[] expected = [0, 1, 2, 4, 5, 8, 9, 11, 13, 36, 40, 49, 81, 89, 99, 119, 121, 143, 729, 819, 891, 999];
        var reachable = Puzzle01.Reachable(Puzzle01.ParseButtons(Example), 3);
        Assert.Equal(expected, reachable.Order());
    }

    [Theory]
    [InlineData(1353, 123, "[*11]")]
    [InlineData(16, 118, "[/7]")]
    [InlineData(808, 101, "[1->8]")]
    [InlineData(8, 0, "[0->8]")]
    [InlineData(173, 123, "[oct]")]
    [InlineData(255, 173, "[oct]")]
    [InlineData(2, 26, "[bksp]")]
    [InlineData(0, 2, "[bksp]")]
    [InlineData(33, 3, "[3]")]
    [InlineData(3, 0, "[3]")]
    public void ButtonTest(long expected, long start, string button)
    {
        Assert.Equal(new BigInteger(expected), Puzzle01.ParseButtons([button])[0](start));
    }
}
