namespace Solutions;
public class DayOneSolution
{
    private readonly IInputProcessor _readerUtility;
    public DayOneSolution()
    {
        string Input = _readerUtility.ReadFileToString("Solutions/Days/DayOneInput.txt");
    }
}
