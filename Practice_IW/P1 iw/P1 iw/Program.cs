using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        double fx;
        double x;
        Console.Write(" Enter value of x: ");
        x = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        Console.Clear();
        //Console.SetCursorPosition(5, 6); 
        if (x < 0 & x >= -5)
            fx = 1 / Math.Pow(x, 2);
        else
        if (x >= 0 & x <= 2)
            fx = Math.Sin(x + 1);
        else
            fx = 2 * x;
        //Console.SetCursorPosition(3, 6)
        //Console.WriteLine(fx);
        Console.WriteLine(" Value fx = {0,5:f3} ", fx);
    }
}