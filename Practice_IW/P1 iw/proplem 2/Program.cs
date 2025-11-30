using System.Globalization;

class Calculator
{
    static void Main()
    {
        Console.WriteLine("Real Number Calculator");

        // Input the first number
        Console.Write("Enter the first number: ");
        double a = double.Parse(Console.ReadLine());

        // Input the second number
        Console.Write("Enter the second number: ");
        double b = double.Parse(Console.ReadLine());

        // Input the operator
        Console.Write("Enter the operator (+, -, *, /): ");
        char symbol = Console.ReadLine()[0];

        // Calculate and display the result
        double f = Calculate(a, b, symbol);
        Console.WriteLine($"Result: {a} {symbol} {b} = {f}");
    }
    static double Calculate(double a, double b, char symbol)
    {
        switch (symbol)
        {
            case '+':
                return a + b;
            case '-':
                return a - b;
            case '*':
                return a * b;
            case '/':
                if (b == 0)
                {
                    Console.WriteLine("Error: Division by zero is not allowed.");
                    Environment.Exit(1);
                }
                return a / b;
            default:
                Console.WriteLine("Error: Invalid operator.");
                Environment.Exit(1);
                return 0; 
        }
    }
}

