using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P6_1
{
    internal class Expense
    {
        // Auto - properties
        public int No { get; set; } // Number
        public decimal MoneyExpenses { get; set; } // Money expenses (euros)
                                                   // Constructor with parameters
        public Expense(int No = 0, decimal MoneyExpenses = 0m)
        {
            this.No = No;
            this.MoneyExpenses = MoneyExpenses;
        }
        // Overriden method (text representation of Expense)
        public override string ToString()
        {
            return string.Format("{0,7:d} {1,16:c2}", No, MoneyExpenses);
        }

    }
}
