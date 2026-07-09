namespace Solutions;
public class Day03Solver
{
    public int SolvePart01(string input)
    {
        // Use dictionary to track each xy cordinate passed.
        // if they don't exist increment the solution counter

        Dictionary<(int x, int y), bool> map = new Dictionary<(int x, int y), bool>();
        var coords = (x: 0,y: 0);
        int solutionCounter = 1;
        bool wasVisited;
        map.Add(coords, true);

        foreach(char movement in input)
        {
            coords = updatedSantaPosition(coords, movement);
            wasVisited = map.ContainsKey(coords);

            if(!wasVisited)
            {
                map.Add(coords, true);
                solutionCounter++;
            }
        }
        return solutionCounter;
    }

    public int SovlePart02(string input)
    {
        throw new NotImplementedException();
    }

    private (int x, int y) updatedSantaPosition((int x, int y) coords, char movement)
    {
            switch(movement)
            {
                case '<':
                    return (coords.x - 1, coords.y);
                case '^':
                    return (coords.x, coords.y + 1);
                case '>':
                    return (coords.x + 1, coords.y);
                case 'v':
                    return (coords.x, coords.y - 1);
                default:
                    throw new ArgumentException(
                        $"Invalid path step provided:\n" +
                        $"Given: {movement}\n" +
                        "Expecting: <, ^, >, v"
                    );
            }
    }

}