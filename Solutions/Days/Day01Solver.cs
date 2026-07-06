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
        return finalValue;
    }

    public int SovlePart02(string puzzleInput)
    {
        int finalValue = 0;
        for(var i = 0; i < puzzleInput.Length; i++)
        {
            finalValue += puzzleInput[i] switch
            {
                '(' => 1,
                ')' => -1,
                _ => throw new ArgumentException("Invalid Character. Must be '(' or ')'")
            };
            if(finalValue < 0)
            {
                return i + 1;
            }
        }
        return 0;
    }
}
