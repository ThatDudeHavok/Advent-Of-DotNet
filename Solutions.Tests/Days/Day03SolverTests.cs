using Solutions;

public class Day03SolverTests
{
    public static TheoryData<string, int> paths =>
    new TheoryData<string, int>
    {
        {">", 2},
        {"<", 2},
        {"^", 2},
        {"v", 2},
        {"^>v<", 4},
        {"^v^v^v^v^v", 2}
    };

    [Theory]
    [MemberData(nameof(paths))]
    public void Day03_Part01(string path, int visitedHouses)
    {
        Assert.Equal(
            visitedHouses,
            new Day03Solver().SolvePart01(path)
        );
    }
}