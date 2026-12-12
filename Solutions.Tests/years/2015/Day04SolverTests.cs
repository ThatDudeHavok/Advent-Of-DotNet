namespace Solutions.Year2015;

public class Day04SolverTests
{
    public static TheoryData<string, int> part01Theories =>
        new TheoryData<string, int>
        {
            {"abcdef", 609043},
            {"pqrstuv", 1048970}
        };
    
    [Theory]
    [MemberData(nameof(part01Theories))]
    public void Day04_Part01_FirstWithFiveLeadingZeros(string key, int lowestValue)
    {
        Assert.Equal(
            lowestValue,
            new Day04Solver().SolvePart01(key)
        );
    }

    [Fact(Skip = "Part 02 looks for one more zero, another test is overkill")]
    public void Day04_Part02_FirstWithSixLeadingZeros()
    {
        
    }
}
