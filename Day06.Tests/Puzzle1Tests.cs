namespace Day06.Tests;

public class Puzzle1Tests
{
    public static readonly string[] Example =
    [
        "7-8",
        "6-9,8",
        "1-4,6",
        "5-7,6,2",
        "9-2,4",
        "3-1",
        "8-3"
    ];

    [Fact]
    public void SolveTest()
    {
        Assert.Equal(6, Puzzle01.Solve(Example));
    }

    [Fact]
    public void FiveByFiveGridTest()
    {
        // Lights numbered row by row, 1..25; the middle is 13. Each line lists right and down neighbours.
        var lines = new List<string>();
        for (var r = 0; r < 5; r++)
        for (var c = 0; c < 5; c++)
        {
            var id = r * 5 + c + 1;
            var others = new List<int>();
            if (c < 4) others.Add(id + 1);
            if (r < 4) others.Add(id + 5);
            if (others.Count > 0) lines.Add($"{id}-{string.Join(',', others)}");
        }

        Assert.Equal(13, Puzzle01.Solve(lines.ToArray()));
    }
}
