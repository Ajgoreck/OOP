using System;

namespace ThirdCSharpConsoleApp
{
    /// <summary>
    /// Data input ...
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            int a;
            int b;
            int sum;

            Console.WriteLine("Enter integer value for a");
            a = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter integer value for b");
            b = int.Parse(Console.ReadLine());
            sum = a + b;
            Console.WriteLine("{0} + {1} = {2}", a, b, sum);
        }
    }
}