using System;
using System.IO;

namespace Solutions;

public interface IInputProcessor
{
    string ReadFileToString(string day);
    List<string> ReadFileToStringList(string day);
}

public class InputProcessor : IInputProcessor
{
    public string ReadFileToString(string day)
    {
        // This will allow me to run commands like
        // dotnet run --project ./Solutions/Solutions.csproj
        // and keep consistancy regardless of where the application executes from
        // var filePath = Path.Combine(AppContext.BaseDirectory, day);
        return File.ReadAllText(GetAbsolutePath(day));
    }

    public List<string> ReadFileToStringList(string day)
    {
        // return File.ReadAllLines(GetAbsolutePath(day)).ToList();
        // List<string> lines = [.. File.ReadLines(GetAbsolutePath(day))];
        return [.. File.ReadLines(GetAbsolutePath(day))];
    }

    private string GetAbsolutePath(string day)
    {
        
        if(day.Length != 2)
        {
            throw new ArgumentException(
                $"Day contains more than two characters {day}"
            );
        }
        var absolutePath = Path.Combine(
            AppContext.BaseDirectory, 
            "Inputs/",
            $"Day{day}Input.txt"
        );
        if (!File.Exists(absolutePath))
        {
            throw new FileNotFoundException(
                $"The file '{absolutePath}' does not exist."
            );
        }
        return absolutePath;
    }
}
