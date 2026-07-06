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
        int enteredBasementAt = 0;
        for(var i = 0; i < puzzleInput.Count(); i++)
        {
            if(puzzleInput[i] == '(')
            {
                finalValue++;
                continue;
            }
            if(puzzleInput[i] == ')') {
                finalValue--;
                if(finalValue < 0) 
                {
                    enteredBasementAt = i;
                    break;
                }
                continue;
            }
            throw new ArgumentException("Invalid Character.");
        }
        return enteredBasementAt + 1;
    }
}
