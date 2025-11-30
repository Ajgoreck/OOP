using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P6_1_2_
{
    internal class Matrix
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

        //public void PrintDaysNotWorked(CustomerCheckout customerCheckouts)
        //{
        //    for (int i = 0; i < n; i++)
        //    {
        //        int daysNotWorked = customerCheckouts.CountDaysNotWorked(i);
        //        Console.WriteLine($" Cash register {i + 1}: {daysNotWorked} days did not work.");
        //    }
        //}
    }
}
