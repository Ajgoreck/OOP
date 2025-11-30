using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Formats.Tar;

class Program
{

    /// <summary>
    /// Read data file
    /// </summary>
    /// <param name="fd"></param>
    /// <returns></returns>
    static List<CountryCurrency> ReadFile(string fd)
    {
        List<CountryCurrency> colection = new List<CountryCurrency>();
        using (StreamReader reader = new StreamReader(fd)) 
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                string[] parts = line.Split(';');
                if (parts.Length >= 3)
                {
                    string countryName = parts[0];
                    double money = double.Parse(parts[1]);
                    double conversionRate = double.Parse(parts[2]);
                    {
                        colection.Add(new CountryCurrency
                        {
                            CountryName = countryName,
                            Money = money,
                            ConversionRate = conversionRate
                        });
                    }
                }
            }
        }
        return colection;
    }

    static double CalculateTotalMoney(List<CountryCurrency> collection)
    {
        double totalEuros = 0;
        foreach (var item in collection)
        {
            double money = item.Money;
            double conversionRate = item.ConversionRate;
            totalEuros = totalEuros + money * conversionRate;
        }
        return totalEuros;
    }
    static void Main(string[] args)
    {
        CultureInfo culture = CultureInfo.CreateSpecificCulture("en-US");
        // Define a function to calculate the total money in euros for a collection
   
        List<CountryCurrency> johnCollection = ReadFile("John.txt");
        List<CountryCurrency> maryCollection = ReadFile("Mary.txt");
        double johnTotalEuros = CalculateTotalMoney(johnCollection);
        double maryTotalEuros = CalculateTotalMoney(maryCollection);
        double totalMoney = johnTotalEuros + maryTotalEuros;


        using (StreamWriter resultsWriter = new StreamWriter("Results.txt"))
        {
            resultsWriter.WriteLine("John's Currencies:");
            resultsWriter.WriteLine("{0,-15} {1,-15} {2,-15}", "Country", "Money (USD)", "Conversion Rate");
            foreach (var item in johnCollection)
            {
                resultsWriter.WriteLine("{0,-15} {1,-15:C2} {2,-15:F4}", item.CountryName, item.Money, item.ConversionRate);
            }
            resultsWriter.WriteLine();

            resultsWriter.WriteLine("Mary's Currencies:");
            resultsWriter.WriteLine("{0,-15} {1,-15} {2,-15}", "Country", "Money (USD)", "Conversion Rate");
            foreach (var item in maryCollection)
            {
                resultsWriter.WriteLine("{0,-15} {1,-15:C2} {2,-15:F4}", item.CountryName, item.Money, item.ConversionRate);
            }
            resultsWriter.WriteLine();

            resultsWriter.WriteLine("Total Money in Euros:");
            resultsWriter.WriteLine("John: {0:F2} EUR", johnTotalEuros);
            resultsWriter.WriteLine("Mary: {0:F2} EUR", maryTotalEuros);
            resultsWriter.WriteLine();

            resultsWriter.WriteLine("Total Money for Both (in EUR):");
            resultsWriter.WriteLine("Total: {0:F2} EUR", totalMoney);
        }
    }
}
