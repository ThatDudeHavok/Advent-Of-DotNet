namespace Solutions;
public class DayOneSolution
{
    public void ConfirmPart01Fundimentals_OpenParen_ReturnsOne()
    {
        var solver = new Day01Solver();
        Assert.Equal(1, solver.SolvePart01("("));
    }
    public void ConfirmPart01Fundimentals_ClosedParen_ReturnsNegOne()
    {
        var solver = new Day01Solver();
        Assert.Equal(-1, solver.SolvePart01("("));
    }
}
