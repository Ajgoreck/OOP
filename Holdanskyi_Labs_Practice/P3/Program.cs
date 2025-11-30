using System.Globalization;

class Program
{
    const int CMaxSize = 100;
    const string CFd = "BicycleData.txt";
    static void Main(string[] args)
    {
        Bicycle[] B = new Bicycle[CMaxSize]; // bicycle data – objet collection
        int n; // number of bicycles
        int criticalAge; // critical age for usable bicycles
        Read(CFd, B, out n, out criticalAge);
        Print("Initial bicycle data", B, n);
        int countUsable;
        double sumUsable;
        MonetaryValue(B, n, 0, criticalAge, 2015, out countUsable, out sumUsable);
        Console.WriteLine("Usable bicycles: {0,3:d} {1,7:f2}", countUsable, sumUsable);
    }
    static void Read(string fv, Bicycle[] B, out int n, out int cA)
    {
        int year;
        double price;
        using (StreamReader reader = new StreamReader(fv))
        {
            string line;
            line = reader.ReadLine();
            string[] parts;
            cA = int.Parse(line);
            line = reader.ReadLine();
            n = int.Parse(line);
            for (int i = 0; i < n; i++)
            {
                line = reader.ReadLine();
                parts = line.Split(';');
                year = int.Parse(parts[0]);
                price = double.Parse(parts[1],CultureInfo.InvariantCulture);
                B[i] = new Bicycle(year, price);
            }
        }
    }
    /// <param name="n">number of bicycles</param>
    static void Print(string header, Bicycle[] B, int n)
    {
        Console.WriteLine(header);
        Console.WriteLine("---------------------");
        Console.WriteLine("| Year | Price |");
        Console.WriteLine("---------------------");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("| {0,5:d} | {1, 8:f2} |",
            B[i].GetYear(),
           B[i].GetPrice());
        }
        Console.WriteLine("---------------------");
        Console.WriteLine();
    }

    static void MonetaryValue(Bicycle[] B, int n, int yStart, int yEnd, int year, out int count, out double sum)
    {
        count = 0;
        sum = 0.0;
        int age;
        for (int i = 0; i < n; i++)
        {
            age = year - B[i].GetYear();
            if ((yStart <= age) && (age <= yEnd))
            {
                sum = sum + B[i].GetPrice();
                count++;
            }
        }
    }

}
