using System;

class Program
{
    public Program()
    {
        Console.WriteLine("I am default constructor");
    }

    static void Main(string[] args)
    {
        Program obj = new Program();
        Program obj1 = new Program();

        Console.ReadLine();
    }
}
