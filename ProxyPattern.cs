using System.Text.RegularExpressions;

namespace Lab3;

public interface ITextReader
{
    char[][] ReadFile(string path);
}

public sealed class SmartTextReader : ITextReader
{
    public char[][] ReadFile(string path)
    {
        return File.ReadAllLines(path)
            .Select(line => line.ToCharArray())
            .ToArray();
    }
}

public sealed class SmartTextChecker : ITextReader
{
    private readonly ITextReader innerReader;

    public SmartTextChecker(ITextReader innerReader)
    {
        this.innerReader = innerReader;
    }

    public char[][] ReadFile(string path)
    {
        Console.WriteLine($"Opening file: {path}");
        var result = innerReader.ReadFile(path);
        Console.WriteLine("File has been read successfully");
        Console.WriteLine($"Rows: {result.Length}");
        Console.WriteLine($"Characters: {result.Sum(row => row.Length)}");
        Console.WriteLine("Closing file");
        return result;
    }
}

public sealed class SmartTextReaderLocker : ITextReader
{
    private readonly ITextReader innerReader;
    private readonly Regex lockedPattern;

    public SmartTextReaderLocker(ITextReader innerReader, string lockedPattern)
    {
        this.innerReader = innerReader;
        this.lockedPattern = new Regex(lockedPattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    }

    public char[][] ReadFile(string path)
    {
        if (lockedPattern.IsMatch(path))
        {
            Console.WriteLine("Access denied!");
            return Array.Empty<char[]>();
        }

        return innerReader.ReadFile(path);
    }
}