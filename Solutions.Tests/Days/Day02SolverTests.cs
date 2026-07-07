namespace Solutions;

public class Day02SolverTests
{
    public static TheoryData<List<string>, int> GetTestData => 
        new TheoryData<List<string>, int>
        {
          {new List<string> {"10x2x3", "1x1x1"}, 125},
          {new List<string> {"1x1x1"}, 7},
          {new List<string> {"2x2x2"}, 28},
          {new List<string> {"23x10x3"}, 688},
          {new List<string> {"10x2x3", "23x10x3"}, 806}
        };
    public static TheoryData<List<string>, int> GetInvalidDataForm =>
        new TheoryData<List<string>, int>
        {
            {new List<string> {"1x2"}, 2},
            {new List<string> {"1"}, 1},
            {new List<string> {"1x2x4x5"}, 4},

        };

    [Theory]
    [MemberData(nameof(GetTestData))]
    public void Day02Test_TestvariousInputs_ShouldAllPass(List<string> input, int expectTotal)
    {
    //     var solver = new Day02Solver();
    //     var solution = solver.SolvePart01(input);
        Assert.Equal(
            expectTotal,
            new Day02Solver().SolvePart01(input)
        );
    }

    [Theory]
    [MemberData(nameof(GetInvalidDataForm))]
    public void Day02Test_GiveInvalidDimensions_ShouldFail(List<string> input, int realArgumentNumbers)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new Day02Solver().SolvePart01(input)
        );
        Assert.Equal(
            $"Invalid configuration. Expecting 3, {realArgumentNumbers} Provided.",
            exception.Message
        );
    }
    
}