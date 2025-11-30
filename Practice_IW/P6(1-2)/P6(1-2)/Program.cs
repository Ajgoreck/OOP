using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P6_1_2_
{
    internal class Program
    {
        const string Cfd = "Data.txt";
        const string Cfr = "Results.txt";
        static void Main(string[] args)
        {
            if (File.Exists(Cfr)) File.Delete(Cfr);
            Matrix tradeCenter = new Matrix();
            Read(Cfd, ref tradeCenter);
            Print(Cfr, tradeCenter, "Initial data");
            Console.WriteLine("Program finished working!");
            using (StreamWriter fr = new StreamWriter(Cfr, true))
            {
                fr.WriteLine();
                fr.WriteLine(" Results");
                fr.WriteLine();
                //1
                fr.WriteLine(" Total number of customers served is: {0}.",
                TotalNumberOfCustomersServed(tradeCenter));
                int averageCustomersPerRegisterPerDay = (int)AverageCustomersPerRegisterPerDay(tradeCenter);
                fr.WriteLine(" Average number of customers served by one cash register in one day: {0}.", averageCustomersPerRegisterPerDay);
                //2.1
                CalculateAndPrintDaysNotWorked(fr, tradeCenter);
                //2.2
                CalculateAndPrintMinCustomersDay(fr, tradeCenter);

            }
        }

        /// <summary>
        /// Reads initial from file to 2D container
        /// </summary>
        /// <param name="fd">Initial data text filename</param>
        /// <param name="tradeCenter">2D container data</param>
        static void Read(string fd, ref Matrix tradeCenter)
        {
            int nn, mm, v;
            string line;
            using (StreamReader reader = new StreamReader(fd))
            {
                line = reader.ReadLine();
                string[] parts;
                nn = int.Parse(line);
                line = reader.ReadLine();
                mm = int.Parse(line);
                tradeCenter.n = nn;
                tradeCenter.m = mm;
                for (int i = 0; i < nn; i++)
                {
                    line = reader.ReadLine();
                    parts = line.Split(';');
                    for (int j = 0; j < mm; j++)
                    {
                        v = int.Parse(parts[j]);
                        tradeCenter.Set(i, j, v);
                    }
                }
            }
        }

        /// <summary>
        /// Prints data of 2D container to a separate file
        /// </summary>
        /// <param name="fv">Result text file name</param>
        /// <param name="tradeCenter">2D container data</param>
        /// <param name="header">Label (note) above table</param>
        static void Print(string fv, Matrix tradeCenter, string header)
        {
            using (StreamWriter fr = new StreamWriter(fv, true)) // append mode
            {
                fr.WriteLine(header);
                fr.WriteLine();
                fr.WriteLine(" Number of cash registers: {0}", tradeCenter.n);
                fr.WriteLine(" Number of days: {0}", tradeCenter.m);
                fr.WriteLine();
                fr.WriteLine(" Number of served customers");
                for (int i = 0; i < tradeCenter.n; i++)
                {
                    for (int j = 0; j < tradeCenter.m; j++)
                        fr.Write("{0,4:d}", tradeCenter.Get(i, j));
                    fr.WriteLine();
                }
            }

        }

        /// <summary>
        /// Finds total number of customers served in 2D container
        /// </summary>
        /// <param name="A">2D container data</param>
        /// <returns>Sum value of all customers served </returns>
        static int TotalNumberOfCustomersServed(Matrix A)
        {
            int sum = 0;
            for (int i = 0; i < A.n; i++)
                for (int j = 0; j < A.m; j++)
                    sum = sum + A.Get(i, j);
            return sum;
        }

        static double AverageCustomersPerRegisterPerDay(Matrix A)
        {
            return (double)TotalNumberOfCustomersServed(A) / (A.n * A.m);
        }

        static void CalculateAndPrintDaysNotWorked(StreamWriter fr, Matrix tradeCenter)
        {
            fr.WriteLine(" Cash registers that did not work:");
            for (int i = 0; i < tradeCenter.n; i++)
            {
                int daysNotWorkedCount = 0;
                for (int j = 0; j < tradeCenter.m; j++)
                {
                    if (tradeCenter.Get(i, j) == 0)
                    {
                        daysNotWorkedCount++;
                    }
                }
                fr.WriteLine($" Cash register {i + 1}: {daysNotWorkedCount} days did not work.");
            }
        }
        static void CalculateAndPrintMinCustomersDay(StreamWriter fr, Matrix tradeCenter)
        {
            int minCustomers = int.MaxValue;
            int minCustomersDay = -1;

            for (int j = 0; j < tradeCenter.m; j++)
            {
                int dailyCustomers = 0;

                for (int i = 0; i < tradeCenter.n; i++)
                {
                    dailyCustomers += tradeCenter.Get(i, j);
                }

                if (dailyCustomers < minCustomers)
                {
                    minCustomers = dailyCustomers;
                    minCustomersDay = j + 1; 
                }
            }

            fr.WriteLine(" Day with the minimum customers served:");
            fr.WriteLine($" Day {minCustomersDay}: {minCustomers} customers were served.");
        }

    }
}
