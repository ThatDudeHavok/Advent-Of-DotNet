using Solutions;

namespace AdventOfDotNet;

class Program
{
    static void Main(string[] args)
    {
        var inputProcessor = new InputProcessor();
        var day01InputLoc = "Solutions/Inputs/DayInput01.txt";
        var day01Input = inputProcessor.ReadFileToString(day01InputLoc);


        Day01Solver solver = new Day01Solver();
        int day01Solution = solver.SolvePart01(day01Input);
    }
}
