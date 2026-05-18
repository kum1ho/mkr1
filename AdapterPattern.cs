namespace Lab3;

public interface IAppLogger
{
    void Log(string message);

    void Warn(string message);

    void Error(string message);
}

public sealed class Logger : IAppLogger
{
    public void Log(string message)
    {
        WriteColored(message, ConsoleColor.Green, "LOG");
    }

    public void Warn(string message)
    {
        WriteColored(message, ConsoleColor.DarkYellow, "WARN");
    }

    public void Error(string message)
    {
        WriteColored(message, ConsoleColor.Red, "ERROR");
    }

    private static void WriteColored(string message, ConsoleColor color, string level)
    {
        var previousColor = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine($"[{level}] {message}");
        Console.ForegroundColor = previousColor;
    }
}

public sealed class FileWriter
{
    private readonly string filePath;

    public FileWriter(string filePath)
    {
        this.filePath = filePath;
    }

    public void Write(string text)
    {
        File.AppendAllText(filePath, text);
    }

    public void WriteLine(string text)
    {
        File.AppendAllText(filePath, text + Environment.NewLine);
    }
}

public sealed class FileLoggerAdapter : IAppLogger
{
    private readonly FileWriter fileWriter;

    public FileLoggerAdapter(FileWriter fileWriter)
    {
        this.fileWriter = fileWriter;
    }

    public void Log(string message)
    {
        WriteLine("LOG", message);
    }

    public void Warn(string message)
    {
        WriteLine("WARN", message);
    }

    public void Error(string message)
    {
        WriteLine("ERROR", message);
    }

    private void WriteLine(string level, string message)
    {
        fileWriter.WriteLine($"[{DateTime.Now:HH:mm:ss}] [{level}] {message}");
    }
}