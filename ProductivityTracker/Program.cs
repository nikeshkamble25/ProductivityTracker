using System;

class Program
{
    static void Main(string[] args)
    {
        int unusedNumber = 42;

        Console.WriteLine("Hello, World!".ToString());

        string message = "Roslynator will find me!";
        Console.WriteLine(message);
    }

    static int Square(int x)
    {
        return 0;
    }
}
