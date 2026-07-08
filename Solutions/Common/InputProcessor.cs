using System;
using System.IO;

namespace Solutions;

public interface IInputProcessor
{
    string ReadFileToString(string leadingZeroDayNum);
    List<string> ReadFileToStringList(string leadingZeroDayNum);
}

public class InputProcessor : IInputProcessor
{
    public string ReadFileToString(string leadingZeroDayNum)
    {
        // This will allow me to run commands like
        // dotnet run --project ./Solutions/Solutions.csproj
        // and keep consistancy regardless of where the application executes from
        // var filePath = Path.Combine(AppContext.BaseDirectory, leadingZeroDayNum);
        return File.ReadAllText(GetAbsolutePath(leadingZeroDayNum));
    }

    public List<string> ReadFileToStringList(string leadingZeroDayNum)
    {
        // return File.ReadAllLines(GetAbsolutePath(leadingZeroDayNum)).ToList();
        // List<string> lines = [.. File.ReadLines(GetAbsolutePath(leadingZeroDayNum))];
        return [.. File.ReadLines(GetAbsolutePath(leadingZeroDayNum))];
    }

    private string GetAbsolutePath(string leadingZeroDayNum)
    {
        
        if(leadingZeroDayNum.Length != 2)
        {
            throw new ArgumentException(
                $"Day contains more than two characters {leadingZeroDayNum}"
            );
        }
        var absolutePath = Path.Combine(
            AppContext.BaseDirectory, 
            "Inputs/",
            $"DayInput{leadingZeroDayNum}.txt"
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
