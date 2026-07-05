using System;
using System.IO;

namespace Solutions;

public interface IInputProcessor
{
    string ReadFileToString(string filePath);
}

public class InputProcessor : IInputProcessor
{
    public string ReadFileToString(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"The file '{filePath}' does not exist.");
        }

        return File.ReadAllText(filePath);
    }
}