using Solutions;

public class Day03SolverTests
{
    public static TheoryData<string, int> part01Paths =>
    new TheoryData<string, int>
    {
        {">", 2},
        {"<", 2},
        {"^", 2},
        {"v", 2},
        {"^>v<", 4},
        {"^v^v^v^v^v", 2}
    };
    public static TheoryData<string, int> part02Paths =>
    new TheoryData<string, int>
    {
        {"^v", 3},
        { "^>v<", 3},
        {"^v^v^v^v^v", 11}
    };

    [Theory]
    [MemberData(nameof(part01Paths))]
    public void Day03_Part01(string path, int routePlan)
    {
        Assert.Equal(
            routePlan,
            new Day03Solver().SolvePart01(path)
        );
    }
    // [Theory]
    // [MemberData(nameof(part02Paths))]
    // public void Day03_Part02(string path, int routePlan)
    // {
    //     Assert.Equal(
    //         routePlan,
    //         new Day03Solver.SolvePart02(routePlan)
    //     )
    // }
}