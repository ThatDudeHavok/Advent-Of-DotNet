namespace Solutions.Year2015;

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
    public static TheoryData<List<string>, int> RibbonVolumData =>
        new TheoryData<List<string>, int>
        {
            {new List<string>(){"2x3x4"}, 34},
            {new List<string>(){"1x1x10"}, 14},
            {new List<string>(){"15x3x4", "2x20x5", "6x6x8"}, 720},
            {new List<string>(){"8x2x5", "3x9x4", "2x5x11"}, 340},
            {new List<string>(){"14x4x6","5x13x5","4x7x12",}, 1059},
            {new List<string>(){"5x5x5"}, 145},
            {new List<string>(){"3x3x9"}, 93},
            {new List<string>(){"2x8x8"}, 148},

        };

    [Theory]
    [MemberData(nameof(GetTestData))]
    public void Day02Test_TestvariousInputs_ShouldAllPass(List<string> input, int expectTotal)
    {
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

    [Theory]
    [MemberData(nameof(RibbonVolumData))]
    public void Day02Test_CheckPresentDimensionsAreSortedCorrectly(
        IList<string> giftDimensions,
        int totalReqRibbon
        )
    {
        var solver = new Day02Solver();
        var ribbonTotals = solver.SolvePart02(giftDimensions);
        Assert.Equal(
            totalReqRibbon,
            ribbonTotals
        );
    }
    
}
