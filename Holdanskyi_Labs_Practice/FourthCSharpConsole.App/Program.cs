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
            double pi = 3.1415;
            double H;
            double R, r;
            double V;
            Console.WriteLine("Enter  value for cone height (H)");
            H = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter  value for cone upper base (r)");
            r =double.Parse(Console.ReadLine());
            Console.WriteLine("Enter  value for cone lower base (R)");
            R = double.Parse(Console.ReadLine());
            V = (1.0 / 3) * pi * H * (R * R + R * r + r * r);
            Console.WriteLine("Cone volume = {0, 5:f}", V);
        }
    }
}