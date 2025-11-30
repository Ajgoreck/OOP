using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P6_1
{
    /// <summary>
    /// Class to store data about single person (family member)
    /// </summary>
    internal class Person
    {
        private string familyMember; // family member who made a purchase
        private decimal expenses; // expenses in one day
        /// <summary>
        /// Constructor with parameters
        /// </summary>
        /// <param name="familyMember"> new value for name of family member</param>
        /// <param name="expenses">new value for day expenses</param>
        public Person(string familyMember, decimal expenses)
        {
            this.familyMember = familyMember;
            this.expenses = expenses;
        }
        // Get the name for family member
        public string GetFamilyMember() { return familyMember; }
        // Get one day expenses
        public decimal GetExpenses() { return expenses; }
    }
}
