using System;
using static Logger;

public class Logger
{
    public  delegate string logger(string message);
    public delegate void logger2(string message);
    private logger _logger;
    Logger(logger _logger)
    {
        this._logger = _logger;

    }

    public static string  LogToConsole(string message)
    {
        //Console.WriteLine($"Log to console: {message}");
        return message;
    }

    public static void LogToScreen(string message)
    {
        Console.WriteLine($"Log to screen: {message}");
    }

    public static void LogToDatabase(string message)
    {
        Console.WriteLine($"Log to database: {message}");
    }
}
public class Program
{
    static void Main(string[] args)
    {
;
        logger logger2 = new logger(LogToConsole);
        string message = logger2.Invoke("This is a log message to screen.");
        Console.WriteLine("Log to screen: ");
        Console.WriteLine(message);

        logger2 logger3 = new logger2(LogToDatabase);
        Console.WriteLine("Log to database: ");
        logger3("This is a log message to database.");
    }
}