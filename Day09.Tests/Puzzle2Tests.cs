namespace Day09.Tests;

public class Puzzle2Tests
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
        Assert.Equal(["F-7#F7", "L7|FJ|", "FJLJFJ", "L7F7L7", "FJ|L7|", "L-J#LJ"], Puzzle02.Repair(Small));
        Assert.Equal(662985, Puzzle02.Solve(Small));
    }

    [Fact]
    public void LargeExampleTest()
    {
        Assert.Equal(
            ["F7F-7F7F-7", "|||FJ||L7|", "||||FJL-J|", "|LJLJF---J", "L--7#L---7",
             "F--JF-7F7|", "|F7#L7||||", "|||F7|LJLJ", "|||||L---7", "LJLJL----J"],
            Puzzle02.Repair(Large));
        Assert.Equal(2663193, Puzzle02.Solve(Large));
    }

    // Two separate rings would satisfy every tile's two connections, but not "one loop".
    [Fact]
    public void RejectsTwoSeparateLoopsTest()
    {
        Assert.Throws<InvalidOperationException>(() => Puzzle02.Repair(["F7#F7", "LJ#LJ"]));
    }

    // An already complete loop is returned unchanged.
    [Fact]
    public void CompleteLoopTest()
    {
        Assert.Equal(["F-7", "|#|", "L-J"], Puzzle02.Repair(["F-7", "|#|", "L-J"]));
    }
}
