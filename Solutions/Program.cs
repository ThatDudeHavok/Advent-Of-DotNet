using System.Runtime.CompilerServices;
using Solutions;
using Solutions.Year2015;

namespace AdventOfDotNet;

class Program
{
    static void Main(string[] args)
    {
        var processor = new InputProcessor();
        // var solver = new Day02Solver();
        // var input = processor.ReadFileToStringList("./Inputs/DayInput02.txt");
        // // var solution = solver.SolvePart01(input);
        // var solutidddddddddddddddddddddddon = solver.SolvePart02(input);
        // bool solutionFound; // Not all challenges return the same data type
        // Console.WriteLine(solution);

        if(args.Length == 0)
        {
            Console.WriteLine("Provide specific day in XX format");
            return;
        }

        string providedDay = args[0];
        switch(providedDay)
        {
            case "01":
                var day01Input = processor.ReadFileToString(providedDay);
                Console.WriteLine(
                    $"Day 01, Part01 Solution: {new Day01Solver().SolvePart01(day01Input)}"
                );
                Console.WriteLine(
                    $"Day 01, Part02 Solution: {new Day01Solver().SovlePart02(day01Input)}"
                );
                break;
            case "02":
                var day02Input = processor.ReadFileToStringList(providedDay);
                Console.WriteLine(
                    $"Day 02, Part02 Solution: {new Day02Solver().SolvePart01(day02Input)}"
                );
                Console.WriteLine(
                    $"Day 02, Part02 Solution: {new Day02Solver().SolvePart02(day02Input)}"
                );
                break;
            case "03":
                var day03Input = processor.ReadFileToString(providedDay);
                Console.WriteLine(
                    $"Day 03, Part01 Solution: {new Day03Solver().SolvePart01(day03Input)}"
                );
                Console.WriteLine(
                    $"Day 03, Part02 Solution: {new Day03Solver().SolvePart02(day03Input)}"
                );
                break;
            case "04":
                var Day04Input = processor.ReadFileToString(providedDay);
                Console.WriteLine(
                    $"Day 04, Part01 Solution: { new Day04Solver().SolvePart01(Day04Input)}"
                );
                Console.WriteLine(
                    $"Day 04, Part02 Solution: { new Day04Solver().SolvePart02(Day04Input)}"
                );
                break;
            default:
                Console.WriteLine("Day provided has not been solved for");
                break;
            
        }


        // structures de
        // Eventually create a dictionary for all the possible days of the
        // month with a for loop. Just don't want to do it right now.
        // TODO!!!!!!!!::::::
        // look into C#'s relfection system to dynamically set method names
        // also consider using a dictionary to scope allowed inputs.
        // if it's not in the dictionary error or use the dictionary too
        // load the explictly need things. But, reflection sounds cooler
        // but for now I want to finish my original goal then I'll comeback
        // if(args.Length >= 0 && args[0].Length <= 2)
        // {
        //     var inputProcssor = new InputProcessor();
        //     string fileLocation;
        //     string methodDay;
        //     switch(args[0])
        //     {
        //         case "01":
        //             fileLocation =
        //                 $"./Inputs/DayInput{args[0]}.txt";
        //             methodDay =
        //                 $"SolvePart{args[0]}";
        //             break;
        //         default:
        //             Console.WriteLine("No valid day provided. Input unreachable");
        //             return;
        //     }

        //     var solver = new 
            
        //     Console.WriteLine()
        // }
        
    }
}
