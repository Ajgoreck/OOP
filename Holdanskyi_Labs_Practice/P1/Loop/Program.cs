namespace Loop
{
    class Program
    {
        static void Main(string[] args)
        {
            int a = 1;
            int b = 11;
            int sum = 0;
            Console.WriteLine("Numbers from 1 to 10 and their squares:");
            for (int i = a; i < b; i++)
            {
                Console.WriteLine("{0} {1}", i, i * i);
                sum++;
            }
            Console.WriteLine(sum);
        }
    }
}