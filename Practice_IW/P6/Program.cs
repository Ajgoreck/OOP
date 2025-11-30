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
                fr.WriteLine(" Total number of customers served is: {0}.",
                TotalNumberOfCustomersServed(tradeCenter));
                fr.WriteLine(" Number of checkout which served the most customers: {0}", CheckOutNumberForMostCustomers(tradeCenter));
                double averageCustomersPerRegisterPerDay = AverageCustomersPerRegisterPerDay(tradeCenter);
                fr.WriteLine(" Average number of customers served by one cash register in one day: {0}.", averageCustomersPerRegisterPerDay);
                CustomerCheckOutContainer CheckoutServedCustomers = new CustomerCheckOutContainer();
                //EeachCheckoutServedCustomers(tradeCenter, CheckoutServedCustomers);
                //PrintCustomerCheckouts(Cfr, "Served customers in checkouts", " --------------------------------\r\n" + "  Checkout No.  Served Customers \r\n" + " -------------------------------- ", CheckoutServedCustomers);

                CustomerCheckOutContainer DayServedCustomers = new CustomerCheckOutContainer(); 
                //EachDayServedCustomers(tradeCenter, DayServedCustomers);
                //PrintCustomerCheckouts(Cfr, "\nServed customers in days", " --------------------------------\r\n" + "      Day        Served Customers \r\n" + " -------------------------------- ", DayServedCustomers);

                //2.1
                CustomerCheckOutContainer DaysNotWorked = new CustomerCheckOutContainer();
                CalculateDaysNotWorked(tradeCenter, DaysNotWorked);
                PrintCustomerCheckouts(Cfr, "\nDays each checkout did not work", " --------------------------------\r\n" + "  Checkout No.  Days Not Worked \r\n" + " -------------------------------- ", DaysNotWorked);


                //2.2
                var (minDay, minCustomers) = CalculateMinimumCustomersServed(tradeCenter);
                    fr.WriteLine();
                    fr.WriteLine(" Day with the minimum number of customers served:");
                    fr.WriteLine(" -------------------------------------------");
                    fr.WriteLine(" Day: {0}", minDay);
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
        /// <summary>      
        /// Calculates total number of customers served in each checkout   
        /// </summary>     
        /// <param name="tradeCenter">2D container (data)</param>
        /// <param name="Customers">1D container of customer checkouts (results)</param>  
        static void EeachCheckoutServedCustomers(Matrix tradeCenter,  CustomerCheckOutContainer CustomerCheckouts)    
        {       
            for (int i = 0; i < tradeCenter.n; i++)    
            {           
                int sum = 0;           
                for (int j = 0; j < tradeCenter.m; j++)    
                    sum = sum + tradeCenter.Get(i, j);        
                // Create a customer checkout (no, number of customers served)
                CustomerCheckout customer = new CustomerCheckout(i + 1, sum);     
                // Add customer checkout to 1D container
                CustomerCheckouts.Add(customer);       
            }    
        }

        /// <summary>    
        /// Prints contents of customer checkouts to file fv using table format  
        /// </summary>      
        /// <param name="fv">Result file name</param> 
        /// <param name="note">Label above table</param>   
        /// <param name="header">Table header information</param>  
        /// <param name="Customers">1D container of customer checkouts</param>   
        static void PrintCustomerCheckouts(string fv, string note, string header, CustomerCheckOutContainer Customers)     
        {         
            using (StreamWriter fr = new StreamWriter(fv, true))    
            {           
                fr.WriteLine(note);        
                fr.WriteLine(header);    
                for (int i = 0; i < Customers.N; i++)    
                {               
                    CustomerCheckout customer = Customers.Get(i);         
                    fr.WriteLine(customer.ToString());         
                }            
                fr.WriteLine("--------------------------------");    
            }    
        }

        /// <summary>      
        /// Calculates total number of customers served in each day     
        /// </summary>     
        /// <param name="tradeCenter">2D container data</param> 
        /// <param name="Customers">1D container of customer checkouts</param>  
        static void EachDayServedCustomers(Matrix tradeCenter, CustomerCheckOutContainer CustomerCheckouts)  
        {           
            for (int j = 0; j < tradeCenter.m; j++)     
            {            
                int sum = 0;            
                for (int i = 0; i < tradeCenter.n; i++)           
                    sum = sum + tradeCenter.Get(i, j);     
                // Create and add customer checkout to 1D container
                CustomerCheckout customer = new CustomerCheckout(j + 1, sum);     
                CustomerCheckouts.Add(customer);         
            }        
        }
        /// <summary>   
        /// Calculates which checkout served the most customers  
        /// </summary> 
        /// <param name="tradeCenter">2D container data</param>   
        /// <returns> number of checkout (row index of matrix)</returns>  
        static int CheckOutNumberForMostCustomers(Matrix tradeCenter)   
        {       
            int max = 0;  
            int nr = 0;  
            for (int i = 0; i < tradeCenter.n; i++)   
            {           
                int sum = 0;     
                for (int j = 0; j < tradeCenter.m; j++)   
                    sum = sum + tradeCenter.Get(i, j);       
                if (sum > max)           
                {             
                    max = sum;      
                    nr = i + 1;    
                }        
            }    
            // Ends outer for loop
             return nr;       
        }

        static void CalculateDaysNotWorked(Matrix tradeCenter, CustomerCheckOutContainer DaysNotWorked)
        {
            for (int i = 0; i < tradeCenter.n; i++)
            {
                int daysNotWorked = 0;

                for (int j = 0; j < tradeCenter.m; j++)
                {
                    if (tradeCenter.Get(i, j) == 0)
                    {
                        daysNotWorked++;
                    }
                }

                // Create and add customer checkout to 1D container
                CustomerCheckout customer = new CustomerCheckout(i + 1, daysNotWorked);
                DaysNotWorked.Add(customer);
            }
        }

        static (int day, int minCustomers) CalculateMinimumCustomersServed(Matrix tradeCenter)
        {
            int minCustomers = int.MaxValue;
            int minDay = -1;

            for (int j = 0; j < tradeCenter.m; j++)
            {
                int totalCustomers = 0;

                for (int i = 0; i < tradeCenter.n; i++)
                {
                    totalCustomers += tradeCenter.Get(i, j);
                }

                if (totalCustomers < minCustomers)
                {
                    minCustomers = totalCustomers;
                    minDay = j + 1; 
                }
            }

            return (minDay, minCustomers);
        }
    }
}