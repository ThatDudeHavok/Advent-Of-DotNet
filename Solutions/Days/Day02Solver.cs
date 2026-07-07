using System.Runtime.CompilerServices;

namespace Solutions;

public class Day02Solver
{
    public int SolvePart01(IList<string> input)
    {
        int totalSqFt = 0;

        foreach(string dimension in input)
        {
            var dimensions = dimension.Split('x').Select(int.Parse).ToList();
            var numberOfDimensions = dimensions.Count();
            if(numberOfDimensions != 3)
            {
                throw new ArgumentException(
                    $"Invalid configuration. Expecting 3, {numberOfDimensions} Provided."
                );
            }
            
            var (length, width, height) = (dimensions[0], dimensions[1], dimensions[2]);
            totalSqFt += CalculateNeededWrappingPaper(length, width, height);
        }

        return totalSqFt;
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
}