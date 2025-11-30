using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P6_1
{
    internal class Matrix
    {
        const int CMaxRows = 100; // max number of rows
        const int CMaxColumns = 7; // max number of columns
        private Person[,] A; // data matrix
        public int n { get; set; } // number of rows
        public int m { get; set; } // number of columns
        /// <summary>
        /// Default constructor (value initialization)
        /// </summary>
        public Matrix()
        {
            n = 0;
            m = 0;
            A = new Person[CMaxRows, CMaxColumns];
        }
        /// <summary>
        /// Sets the value to matrix variable
        /// </summary>
        /// <param name="i">matrix row index</param>
        /// <param name="j">matrix column index</param>
        /// <param name="v"> (new) value of family expenses (Person object) </param>
        public void Set(int i, int j, Person v)
        {
            A[i, j] = v;
        }
        /// <summary>
        /// Gets the value from matrix variable
        /// </summary>
        /// <param name="i">matrix row index</param>
        /// <param name="j">matrix column index</param>
        /// <returns>Family expenses in a day (person object)</returns>
        public Person Get(int i, int j)
        {
            return A[i, j];
        }
    }

}

