using System;


//public delegate int  del(int a ,int b);
//public delegate void Conct(string message1, string message2);

public class Program
{
    static void Main(string[] args)
    {

        //del del1 = new del(Add);
        //int result = del1(2, 3);
        //Console.WriteLine($"Result: {result}");

        //Conct conct = new Conct(Concat);
        //conct("Hello", "World");


        Func<int, int, int> del1 = Add;
        Func<string, string, string> del2 = Concat;
        Func<double, double, string,double> del3 = DoubleSume;
        Func<int, int, int> del4 = (int a, int b)=>a + b;
        Func<string, string, string,string> del5 = (string a, string b,string c) => a + " " + b + " " + c;
        Action<int, int> del6 = Add2;
        Predicate<int> Del7 = IsEven;
        Action<int, int> printSum = (a, b) => Console.WriteLine(a + b); printSum(2, 3); // Prints 5
        Predicate<int> check = IsPositive;//It is a built-in delegate used to ask a true-or-false question about one value.






        int result = del1(2, 4);
        string result2 = del2("Hello", "World");
        double result3 = del3(23.5, 7.9, "+");
        int result4 = del4(5, 10);
        string result5 = del5("Lambda", "Expression","With Fuct Delegate");
        bool IsEvenResult = Del7(4);
        bool result7 = check(-5);

        Console.WriteLine($"Result: {result}");
        Console.WriteLine(result2);
        Console.WriteLine(result3);
        Console.WriteLine(result4);
        Console.WriteLine(result5);
        del6(20, 4);//Action is a built-in delegate type for a method that returns void.
                    //It can receive parameters, but it cannot return a value.
        Console.WriteLine(IsEvenResult);
        Console.WriteLine(result7); // True


        Console.WriteLine("Press any key to exit.");
        Console.ReadKey();

    }

    static bool IsPositive(int number)
    {
        return number > 0;
    }
    public static bool  IsEven(int number)
    {
               return number % 2 == 0;
    }
    public  static int  Add(int a ,int b)
    {
        return a + b;

    }

    public static void Add2(int a, int b)
    {
        Console.WriteLine($"Sum: {a + b}");
    }
    public static string  Concat(string a, string b)
    {
       
        return a + " " + b;
    }

    public static double DoubleSume(double a ,double b , string op)
    {
        if (op =="+")
        {
            return a + b;
        }
        return 0;
    }

    public static string Concat2(string a, string b)
    {
        return a + " " + b;
    }

}


