using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P6_1
{
    internal class ExpenseContainer
    {
        const int CMax = 100; // maximum number of expenses
        private Expense[] Expenses; // expense data
        public int N { get; private set; } // Auto-property: count of expenses
        /// <summary>
        /// Default constructor (initialization)
        /// </summary>
        public ExpenseContainer()
        {
            N = 0;
            Expenses = new Expense[CMax]; // memory allocation
        }
        //-------------------------Interface methods in 1D container-----------------
        /// <summary>
        /// Returns the expense from container by index
        /// </summary>
        /// <param name="i">Expense number (index) from array</param>
        /// <returns>Expense (object)</returns>
        public Expense Get(int i) { return Expenses[i]; }
        /// <summary>
        /// Add expense to the end of array
        /// </summary>
        /// <param name="expense">Expense to be added</param>
        public void Add(Expense expense) { Expenses[N++] = expense; }
    }
}
