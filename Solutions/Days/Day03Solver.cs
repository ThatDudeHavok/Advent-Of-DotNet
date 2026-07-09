using System.Data.Common;
using System.Data.SqlTypes;
using System.Reflection.PortableExecutable;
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
        int solutionCounter = 1;

        var santa = new Coordinate(X: 0,Y: 0);

        HashSet<Coordinate> map = new HashSet<Coordinate>()
        {
            new Coordinate(X: 0, Y:0)
        };

        foreach(char movement in input)
        {
            santa = updatedSantaPosition(santa, movement);

            if(map.Add(santa)) solutionCounter++;
        }
        return solutionCounter;
    }

    public int SolvePart02(string input)
    {
        var solutionCounter = 1;

        var realSantaLocation = new Coordinate(X: 0, Y: 0);
        var roboSantaLocation = new Coordinate(X: 0, Y: 0);


        HashSet<Coordinate> deliveries = new HashSet<Coordinate>()
        {
            new Coordinate(X: 0, Y: 0)
        };

        for(var i = 0; i < input.Length; i++)
        {
            var direction = input[i];
            if(i % 2 == 0)
            {
                realSantaLocation = updatedSantaPosition(realSantaLocation, direction);
                if(deliveries.Add(realSantaLocation)) solutionCounter++;
            } else {
                roboSantaLocation = updatedSantaPosition(roboSantaLocation, direction);
                if(deliveries.Add(roboSantaLocation)) solutionCounter++;
            }
        }
        return solutionCounter;
    }

    private Coordinate updatedSantaPosition(Coordinate coords, char movement)
    {
        switch(movement)
        {
            case '<':
                return coords.moveWest();
            case '^':
                return coords.moveNorth();
            case '>':
                return coords.moveEast();
            case 'v':
                return coords.moveSouth();
            default:
                throw new ArgumentException(
                    $"Invalid path step provided:\n" +
                    $"Given: {movement}\n" +
                    "Expecting: <, ^, >, v"
                );
        }
    }

}
