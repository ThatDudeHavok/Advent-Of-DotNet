using System.Diagnostics;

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
                continue;
            } 
            if(c== ')') {
                finalValue--;
                continue;
            }
            throw new ArgumentException("Invalid Character.");
        }

        Console.WriteLine(puzzleInput);
        return finalValue;

    }
}
