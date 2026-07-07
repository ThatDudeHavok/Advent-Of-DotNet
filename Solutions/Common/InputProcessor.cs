using System;
using System.IO;

namespace Solutions;

public interface IInputProcessor
{
    string ReadFileToString(string filePath);
}

public class InputProcessor : IInputProcessor
{
    public string ReadFileToString(string relativePath)
    {
        // This will allow me to run commands like
        // dotnet run --project ./Solutions/Solutions.csproj
        // and keep consistancy regardless of where the application executes from
        // var filePath = Path.Combine(AppContext.BaseDirectory, relativePath);
        return File.ReadAllText(GetAbsolutePath(relativePath));
    }

    public List<string> ReadFileToStringList(string relativePath)
    {
        // return File.ReadAllLines(GetAbsolutePath(relativePath)).ToList();
        // List<string> lines = [.. File.ReadLines(GetAbsolutePath(relativePath))];
        return [.. File.ReadLines(GetAbsolutePath(relativePath))];
    }

    private string GetAbsolutePath(string relativePath)
    {
        
        // consider modification so that only parameter passed is the day number
        var absolutePath = Path.Combine(AppContext.BaseDirectory, relativePath);
        if (!File.Exists(absolutePath))
        {
            throw new FileNotFoundException($"The file '{absolutePath}' does not exist.");
        }
        return absolutePath;
    }
}
