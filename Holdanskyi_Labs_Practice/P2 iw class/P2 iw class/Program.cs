using System;
using System.Globalization;

class Program
{
    static double MinValue(double a,double b, double c, double d)
    {
        double m = 100000;
        if (a <= m)
        {
            m = a;
        }
        if (b <= m)
        {
            m = b;
        }
        if (c <= m)
        {
            m = c;
        }
        if (d <= m)
        {
            m = d;
        }
        return m;
    }
    static void Main(string[] args)
    {
        Person p1 = new Person("", 0, 0);
        Person p2 = new Person("", 0, 0);
        Person p3 = new Person("", 0, 0);
        Person p4 = new Person("", 0, 0);

        Console.WriteLine("Enter data for Person 1:");
        p1.InputData();

        Console.WriteLine("\nEnter data for Person 2:");
        p2.InputData();

        Console.WriteLine("\nEnter data for Person 3:");
        p3.InputData();

        Console.WriteLine("\nEnter data for Person 4:");
        p4.InputData();

        PrintAll(p1, p2, p3, p4);
        double averegeweight = (p1.GetWeight() + p2.GetWeight() + p3.GetWeight() + p4.GetWeight()) / 4; ;
        double minheight = MinValue(p1.GetHeight(), p2.GetHeight(), p3.GetHeight(), p4.GetHeight());
        Console.WriteLine(minheight);
        if (p1.GetHeight() == minheight)
        { 
            PrintPerson(p1);
            minheight = p1.GetHeight();
        }
        if (p2.GetHeight() == minheight)
        {
            PrintPerson(p2);
            minheight = p2.GetHeight();
        }
        if (p3.GetHeight() == minheight)
        {
            PrintPerson(p3);
            minheight = p3.GetHeight();
        }
        if (p4.GetHeight() == minheight)
        {
            PrintPerson(p4);
            minheight = p4.GetHeight();
        }
        Console.WriteLine("Averege weight is : {0} ", averegeweight);
    }
    static void PrintPerson(Person p)
    {
        CultureInfo culture = CultureInfo.CurrentCulture;
        //string cur = string.Format(culture, "{0:c2}", p.GetName());
        Console.WriteLine("| {0,-10} | {1} | {2,10:f} |",
        p.GetName(),
        p.GetHeight(),
        p.GetWeight());
    }
    static void PrintAll(Person p1, Person p2, Person p3, Person p4)
    {
        Console.WriteLine("Initial data of persons:");
        Console.WriteLine("----------------------------------------------");
        Console.WriteLine("|    Name    |    Price    |    Quantity    |");
        Console.WriteLine("----------------------------------------------");
        PrintPerson(p1);
        PrintPerson(p2);
        PrintPerson(p3);
        PrintPerson(p4);
        Console.WriteLine("----------------------------------------------");
    }
}