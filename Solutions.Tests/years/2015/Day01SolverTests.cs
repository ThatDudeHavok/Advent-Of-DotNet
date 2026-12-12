namespace Solutions.Year2015;
public class Day01SolverTests
{
    [Fact]
    public void ConfirmPart01Fundimentals_OpenParen_ReturnsOne()
    {
        var solver = new Day01Solver();
        Assert.Equal(1, solver.SolvePart01("("));
    }
    [Fact]
    public void ConfirmPart01Fundimentals_ClosedParen_ReturnsNegOne()
    {
        var solver = new Day01Solver();
        Assert.Equal(-1, solver.SolvePart01(")"));
    }

    [Theory]
    [InlineData("!")]
    [InlineData("@")]
    [InlineData("#")]
    [InlineData("$")]
    [InlineData("%")]
    [InlineData("^")]
    [InlineData("&")]
    [InlineData("*")]
    [InlineData("[")]
    [InlineData("]")]
    public void ConfirmPart01Fundimentals_InvalidSymbol_TossesCustomException(
        string invalidCharacter
    )
    {
        var solver = new Day01Solver();
        var exception = Assert.Throws<ArgumentException>(
            () => solver.SolvePart01(invalidCharacter)
        );
        Assert.Equal("Invalid Character.", exception.Message);
    }

    [Theory]
    [InlineData("((()))", 0)]
    [InlineData("(((())", 2)]
    [InlineData("))))(())", -4)]
    [InlineData("(()((()()))))", -1)]
    public void CheckPart01Solutions_ReturnsCorrectAmount(
        string validInput,
        int validTotal
    )
    {
        var solver = new Day01Solver();
        var solution = solver.SolvePart01(validInput);

        Assert.Equal(validTotal, solution);    
    }

    [Theory]
    [InlineData("())", 3)]
    [InlineData("(())(()))", 9)]
    [InlineData("(()))((()))", 5)]
    public void Part01Solution_ReturnWhenEntersBasement(
        string validInput,
        int expectedEntracePosition
    )
    {
        var solver = new Day01Solver();
        var solution = solver.SovlePart02(validInput);
        Assert.Equal(expectedEntracePosition, solution);
    }
}
