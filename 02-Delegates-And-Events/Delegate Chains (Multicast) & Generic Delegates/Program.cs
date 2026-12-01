using System;


delegate void Del(string message);
delegate string Del2(string message);
public class Program
{
    static void Main(string[] args)
    {
        //MyClass myClass = new MyClass();
        //Del del1=new Del(myClass.MethodOne);
        //Console.WriteLine(del1.Method); // it will print the method name
        //Console.WriteLine(del1.Target);// it will print the instance of the class if it is a static it will be null
        //                               // because static methods do not have a target instance
        //del1 += MethodTwo;
        //del1 += MethodThree;
        //var invocationList = del1.GetInvocationList();
        //del1("My Input");


        Del2 del2 = new Del2(methodFour);
        del2 += methodFive;
        var invocationList2 = del2.GetInvocationList();
        Console.WriteLine( del2("My Output")); //  if it is return type , it will be overridden by the last method in the invocation list
                                               //so the output will be "Method Five: My Output" because methodFive is the last method in the invocation list

        Console.WriteLine("Press any key to exit.");
        Console.ReadKey();


    }


    static string methodFour(string message)
    {
        return $"Method Four: {message}";
    }
    static string methodFive(string message)
    {
        return $"Method Five: {message}";
    }
    static void MethodTwo(string message)
    {
        Console.WriteLine($"Method Two: {message}");
    }
    static void MethodThree(string message)
    {
        Console.WriteLine($"Method Three: {message}");
    }

}

public class MyClass
{
    public void MethodOne(string message)
    {
        Console.WriteLine($"Method One: {message}");
    }
}
