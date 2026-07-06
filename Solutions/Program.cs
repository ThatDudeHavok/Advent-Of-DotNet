using Solutions;

namespace AdventOfDotNet;

class Program
{
    static void Main(string[] args)
    {
        var inputProcessor = new InputProcessor();
        var day01InputLoc = "Solutions/Inputs/DayInput01.txt";


        Day01Solver solver = new Day01Solver();
        // int day01Solution =
        //     solver.SolvePart01(inputProcessor.ReadFileToString(day01InputLoc));
    }
}
