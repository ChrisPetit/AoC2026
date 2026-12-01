namespace Day01.Tests;

public class Puzzle2Tests
{
    [Fact]
    public void SolveTest()
    {
        var input = new[]
        {
            "57",
            "57",
            "55",
            "57",
            "76",
            "78",
            "57",
            "45",
            "43",
            "78",
            "43",
            "76",
            "43",
            "78",
            "57",
            "45",
            "57",
            "76",
            "43",
            "43",
            "76"
        };

        var result = Puzzle02.Solve(input);
        Assert.Equal(193050, result);
    }
}
