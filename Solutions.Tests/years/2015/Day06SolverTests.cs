using Xunit;

namespace Solutions;

public class Day06SolverTests
{
    public static TheoryData<string, int> part01Theories =>
    new TheoryData<string, int>
    {
        {"abcdef", 609043},
        {"pqrstuv", 1048970}
    };


    [Fact]
    public void AdventTests()
    {
    }
}
