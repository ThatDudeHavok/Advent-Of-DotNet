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
        var filePath = GetAbsolutePath(relativePath);
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"The file '{filePath}' does not exist.");
        }

        return File.ReadAllText(filePath);
    }

    private string GetAbsolutePath(string relativePath)
    {
        // consider modification so that only parameter passed is the day number
        return Path.Combine(AppContext.BaseDirectory, relativePath);
    }
}