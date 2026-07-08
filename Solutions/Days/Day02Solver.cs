using System.Runtime.CompilerServices;

namespace Solutions;

public class Day02Solver
{
    public int SolvePart01(IList<string> input)
    {
        int totalSqFt = 0;

        foreach(string dimension in input)
        {
            var dimensions = ParseListOfDimensions(dimension);
            var (length, width, height) = (dimensions[0], dimensions[1], dimensions[2]);
            totalSqFt += CalculateNeededWrappingPaper(length, width, height);

        }

        return totalSqFt;
    }

    public int SolvePart02(IList<string> input)
    {
        int requiredRibbonFeet = 0;
        foreach(string unsortedDimensions in input)
        {
        //     var dimensions = ParseListOfDimensions(dimension);
        //     var orderedDimensions = sortDimensions(dimensions);
            var dimensions = SortDimensionsAscending(ParseListOfDimensions(unsortedDimensions));

            // length * width * height == ribbon
            // 1stSmallest + 1stSmallest + 2ndSmallest + 2ndSmallest == wrapping amount

            int totalForBow = dimensions[0] * dimensions[1] * dimensions[2];
            int totalForWrapping = dimensions[0] + dimensions[0] + dimensions[1] + dimensions[1];
            requiredRibbonFeet += totalForWrapping + totalForWrapping;

            // requiredRibbonFeet += dimensions[0] * dimensions[1] * dimensions[2];
            // requiredRibbonFeet += dimensions[0] + dimensions[0] + dimensions[1] + dimensions[1];
        }
        throw new Exception("it's fucked, coming back later saving this for the lates of ers");
        return requiredRibbonFeet;

    }

    private int CalculateNeededWrappingPaper(int length, int width, int height)
    {
        var lengthWidth = length*width;
        var widthHeight = width*height;
        var heightLength = height*length;

        int smallestSize = Math.Min(lengthWidth, Math.Min(widthHeight, heightLength));

        // int smallestSize;

        // smallestSize = lengthWidth;

        // if (smallestSize > heightLength) smallestSize = heightLength;
        // if (smallestSize > widthHeight) smallestSize = widthHeight;


        return 2 * lengthWidth + 2 * widthHeight + 2 * heightLength + smallestSize;
    }

    private IList<int> ParseListOfDimensions(string unprocessedDimensions)
    {
        var dimensions = unprocessedDimensions.Split('x').Select(int.Parse).ToList();
        var numberOfDimensions = dimensions.Count();
        if(numberOfDimensions != 3)
        {
            throw new ArgumentException(
                $"Invalid configuration. Expecting 3, {numberOfDimensions} Provided."
            );
        }
        return dimensions;
    }

    private IList<int> SortDimensionsAscending(IList<int> unsortedDimensions)
    {
        IList<int> sortedDimensions = new List<int>(){unsortedDimensions[0]};
        for(var i = 1; i < 3; i++)
        {
            var dimensionsSorted = sortedDimensions.Count();
            var dimensionToSort = unsortedDimensions[i];
            for(var u = 0; u < dimensionsSorted; u++)
            {
                if(dimensionToSort < sortedDimensions[u])
                {
                    sortedDimensions.Insert(u, dimensionToSort);
                    break;
                } else if(u == dimensionsSorted - 1)
                {
                    sortedDimensions.Add(dimensionToSort);
                }
            }
        }
        return sortedDimensions;
    }
}