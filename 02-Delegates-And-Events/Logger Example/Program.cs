using System;
using static Logger;
public class Logger
{
    public  delegate string logger(string message);
    public delegate void logger2(string message);
    private logger _logger;
    public static string  LogToConsole(string message)
    {
      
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

//Execution flow
//1. Create delegate


//   new logger(LogToConsole)
//   A delegate instance references LogToConsole.
//2. Invoke delegate

//   logger1("Hello")
//   The runtime invokes the delegate's Invoke method.
//3. Execute referenced method

//   LogToConsole("Hello")
//   The actual method executes.
//4. Produce output
   
//   Log to console: Hello
//   The method writes to the console.