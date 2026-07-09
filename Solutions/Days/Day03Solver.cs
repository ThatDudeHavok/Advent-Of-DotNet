using System.Data.Common;
using System.Data.SqlTypes;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

namespace Solutions;

public readonly record struct Coordinate(int X, int Y)
{
    public Coordinate moveNorth() => new(X, Y+1);
    public Coordinate moveEast() => new(X + 1, Y);
    public Coordinate moveSouth() => new(X, Y - 1);
    public Coordinate moveWest() => new(X - 1, Y);
};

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
        var solutionCounter = 1;
        var realSanta = new Santa();
        var roboSanta = new Santa();

        Dictionary<Coordinate, List<Guid>> map = new Dictionary<Coordinate, List<Guid>>();

        for(var i = 0; i < input.Length; i++)
        {

            throw new NotImplementedException("read over the important text below");
            // IMPORTANT IMPORTANT IMPORTANT IMPORTANT IMPORTANT IMPORTANT IMPORTANT IMPORTANT
            // Misunderstood the problem. track if any santa has entered a house
            // and count that once. Do NOT count for each santa. If real and
            // and robo enter the same house it only counts as one time instead
            // of counting as two
            // IMPORTANT IMPORTANT IMPORTANT IMPORTANT IMPORTANT IMPORTANT IMPORTANT IMPORTANT
            Santa workingSanta;
            var direction = input[i];
            if(i % 2 == 0)
            {
                workingSanta = realSanta;
            } else {
                workingSanta = roboSanta;
            }
            workingSanta.UpdatePosition(direction);
            if(map.TryGetValue(workingSanta.Position, out var visitors))
            {
                if(!visitors.Contains(workingSanta.Id))
                {
                    visitors.Add(workingSanta.Id);
                    solutionCounter++;
                }
            } else {
                map.Add(workingSanta.Position, new List<Guid>() {workingSanta.Id});
            }
        }
        return solutionCounter;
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

public class Santa
{
    public Coordinate Position {get;set;} = new Coordinate(X: 0, Y: 0);
    public Guid Id {get;} = Guid.NewGuid();

    public void UpdatePosition(char direction)
    {
        switch(direction)
        {
            case '<':
                Position = Position.moveWest();
                break;
            case '^':
                Position = Position.moveNorth();
                break;
            case '>':
                Position = Position.moveEast();
                break;
            case 'v':
                Position = Position.moveSouth();
                break;
            default:
                throw new ArgumentException(
                    $"Invalid path step provided:\n" +
                    $"Given: {direction}\n" +
                    "Expecting: <, ^, >, v"
                );
        }
    }
}