namespace Solutions;
public class Day03Solver
{
    public int SolvePart01(string input)
    {
        // Use dictionary to track each xy cordinate passed.
        // if they don't exist increment the solution counter

        Dictionary<(int x, int y), bool> map = new Dictionary<(int x, int y), bool>();
        int solutionCounter = 1;
        int xCoord = 0;
        int yCoord = 0;
        bool wasVisited;
        map.Add((xCoord, yCoord), true);

        foreach(char movement in input)
        {
            switch(movement)
            {
                case '<':
                    xCoord--;
                    break;
                case '^':
                    yCoord++;
                    break;
                case '>':
                    xCoord++;
                    break;
                case 'v':
                    yCoord--;
                    break;
                default:
                    throw new ArgumentException(
                        $"Invalid path step provided:\n" +
                        $"Given: {movement}\n" +
                        "Expecting: <, ^, >, v"
                    );
            }
            wasVisited = map.ContainsKey((xCoord, yCoord));
            if(!wasVisited)
            {
                map.Add((xCoord, yCoord), true);
                solutionCounter++;
            }
        }
        return solutionCounter;
    }

}