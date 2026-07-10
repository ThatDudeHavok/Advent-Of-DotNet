public class Day04SolverTests
{
    public static TheoryData<string, int> part01Keys =>
        new TheoryData<string, int>
        {
            {"abcdef", 609043},
            {"pqrstuv", 1048970}
        };
    
    public void Day04_Part01_ValidInputs(string key, int lowestValue)
    {
        Assert.Equal(
            lowestValue,
            new Day04Solver().SolvePart01(key)
        );
    }
}