//  Command below to run scaffolder
//  dotnet run --project ./Solutions/Solutions.csproj <day> <year>

if (args.Length != 2)
{
    Console.Error.WriteLine("Usage: AoCScaffolder <day> <year>");
    return 1;
}

if (!int.TryParse(args[0], out int day))
{
    Console.Error.WriteLine("Day must be a numeric value.");
    return 1;
}

if(!int.TryParse(args[1], out int year))
{
    Console.Error.WriteLine("Year must be a numeric value.");
    return 1;
}

if (day is < 1 or > 31)
{
    Console.Error.WriteLine("Day must be between 1 and 31.");
    return 1;
}

string formattedDay = day.ToString("D2");
string solutionRoot = Directory.GetCurrentDirectory();

bool solutionFileExists = Directory
    .EnumerateFiles(solutionRoot, "*.sln", SearchOption.TopDirectoryOnly)
    .Any();

if (!solutionFileExists)
{
    Console.Error.WriteLine(
        $"No .sln file found in current directory: {solutionRoot}"
    );
    Console.Error.WriteLine(
        "Run AoCScaffolder from the solution root."
    );

    return 1;
}

string solverDirectory = Path.Combine(
    solutionRoot,
    "Solutions",
    "years",
    year.ToString()
);

string testDirectory = Path.Combine(
    solutionRoot,
    "Solutions.Tests",
    "years",
    year.ToString()
);

string solverPath = Path.Combine(
    solverDirectory,
    $"Day{formattedDay}Solver.cs"
);

string testPath = Path.Combine(
    testDirectory,
    $"Day{formattedDay}SolverTests.cs"
);

bool solverExists = File.Exists(solverPath);
bool testExists = File.Exists(testPath);

if (solverExists || testExists)
{
    Console.WriteLine("One or more files already exist:");

    if (solverExists)
    {
        Console.WriteLine($"- {solverPath}");
    }

    if (testExists)
    {
        Console.WriteLine($"- {testPath}");
    }

    Console.Write(
        "Continue without overwriting existing files? (y/n): "
    );

    string? response = Console.ReadLine();

    if (!string.Equals(
        response,
        "y",
        StringComparison.OrdinalIgnoreCase
    ))
    {
        Console.WriteLine("Scaffolding cancelled.");
        return 0;
    }
}

Directory.CreateDirectory(solverDirectory);
Directory.CreateDirectory(testDirectory);

string solverContents = $$"""
namespace Solutions;

public class Day{{formattedDay}}Solver
{
    public string SolvePart01(string input)
    {
        throw new NotImplementedException();
    }

    public string SolvePart02(string input)
    {
        throw new NotImplementedException();
    }
}
""";

string testContents = $$"""
using Xunit;

namespace Solutions;

public class Day{{formattedDay}}SolverTests
{
    [Fact]
    public void AdventTests()
    {
    }
}
""";

if (!solverExists)
{
    File.WriteAllText(
        solverPath,
        solverContents
    );

    Console.WriteLine(
        $"Created {solverPath}"
    );
}

if (!testExists)
{
    File.WriteAllText(
        testPath,
        testContents
    );

    Console.WriteLine(
        $"Created {testPath}"
    );
}

return 0;
