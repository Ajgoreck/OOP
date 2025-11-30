using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P6
{
    /// <summary>
    /// Class to store data served customers by cashiers
    /// </summary>
    class Matrix
    {
        const int CMaxRows = 10; // max number of rows (cashiers)
        const int CMaxColumns = 100; // max number of columns (days)
        private int[,] A; // data matrix (2D)
                          // Auto-properties
        public int n { get; set; } // number of rows (cashier count)
        public int m { get; set; } // number of columns (day count)
        /// <summary>
        /// Default constructor (value initialization)
        /// </summary>
        public Matrix()
        {
            n = 0;
            m = 0;
            A = new int[CMaxRows, CMaxColumns];
        }
        /// <summary>
        /// Sets the value to matrix variable
        /// </summary>
        /// <param name="i">matrix row (cashier) index</param>
        /// <param name="j">matrix column (day) index</param>
        /// <param name="v"> (new) value of number of customers to be served </param>
        public void Set(int i, int j, int v)
        {
            A[i, j] = v;
        }
        /// <summary>
        /// Gets the value from matrix variable
        /// </summary>
        /// <param name="i">matrix row (cashier) index</param>
        /// <param name="j">matrix column (day) index</param>
        /// <returns>number of customers to be served</returns>
        public int Get(int i, int j)
        {
            return A[i, j];
        }
        public void PrintDaysNotWorked(CustomerCheckOutContainer customerCheckouts)
        {
            for (int i = 0; i < n; i++)
            {
                int daysNotWorked = customerCheckouts.CountDaysNotWorked(i);
                Console.WriteLine($" Cash register {i + 1}: {daysNotWorked} days did not work.");
            }
        }
    }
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
                var daysNotWorkedCounts = tradeCenter.CalculateDaysNotWorked(customerCheckouts);
                foreach (var entry in daysNotWorkedCounts)
                {
                    fr.WriteLine($" Cash register {entry.Key + 1}: {entry.Value} days did not work.");
                }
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
    }
}
