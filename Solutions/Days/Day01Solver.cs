namespace Solutions;

public class Day01Solver
{
    public int SolvePart01(string puzzleInput)
    {
        int finalValue = 0;

        foreach(char c in puzzleInput)
        {
            if(c == '(')
            {
                finalValue++;
            } else {
                finalValue--;
            }
        }

        Console.WriteLine(puzzleInput);
        return finalValue;

    }
}
