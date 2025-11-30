using System;

namespace SecondCSharpConsole.App
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        internal class Program
        {
            static void Main(string[] args)
            {
                int a = 3;
                int b = 8;
                int sum = a + b;
                Console.Write("{0] + {1} = ", a, b);
                Console.WriteLine("{0} ", sum);
            }
        }
    }
}