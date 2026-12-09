namespace Day09.Tests;

public class Puzzle1Tests
{
    private static readonly string[] Small = ["...#..", "......", "F...F.", "L..7..", "......", "...#.."];

    private static readonly string[] Large =
    [
        "..........", ".|.F..|...", "..|....-..", "...L.F-..J", "L...#...-.",
        ".....-...|", "..7#L..|..", "|.........", "..||..-.-.", ".........."
    ];

    [Fact]
    public void SmallExampleTest()
    {
        Assert.Equal(290521, Puzzle01.Solve(Small));
    }

    [Fact]
    public void SmallExampleBoardTest()
    {
        Assert.Equal(["F-7#F7", "L.....", "F..JF.", "L..7..", "F.....", "L-J#LJ"], Puzzle01.Deduce(Small));
    }

    // Nothing damaged: just the print times.
    [Fact]
    public void LoopTest()
    {
        Assert.Equal(50104, Puzzle01.Solve(["F-7", "|#|", "L-J"]));
    }

    [Fact]
    public void LargeExampleTest()
    {
        Assert.Equal(1853455, Puzzle01.Solve(Large));
    }

    [Fact]
    public void LargeExampleBoardTest()
    {
        Assert.Equal(
            ["F7F-.....7", "|||F..|L..", "..||FJL-..", "...LJF-..J", "L..7#L..-7",
             "F..JF-.F7|", "|F7#L..|||", "|||F...JLJ", "||||..---7", "LJLJL----J"],
            Puzzle01.Deduce(Large));
    }

    // Bottom-right of a 26×3 board: factor 1 + 25 + 2000, J costs 13.
    [Fact]
    public void PositionFactorTest()
    {
        var board = Enumerable.Repeat("###", 25).Append("##J").ToArray();
        Assert.Equal(26338, Puzzle01.PrintTime(board));
    }
}
