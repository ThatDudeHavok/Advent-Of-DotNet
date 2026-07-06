namespace Solutions;
public class DayOneSolution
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
}
