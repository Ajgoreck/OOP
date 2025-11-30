namespace Conditions
{
    class Program
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <= 50; i++)
            {
                Console.Write('*');
                if (i % 5 == 0)
                    Console.WriteLine("");
            }
            Console.WriteLine("");
        }
    }
}
