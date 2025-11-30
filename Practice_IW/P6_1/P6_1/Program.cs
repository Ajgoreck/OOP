using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P6_1
{
    internal class Program
    {
        const string Cfd = "FamilyExpensesData.txt";
        const string Cfr = "Results.txt";
        static void Main(string[] args)
        {
            if (File.Exists(Cfr)) File.Delete(Cfr);
            Matrix familyExpenses = new Matrix();
            Read(Cfd, ref familyExpenses);
            Print(Cfr, familyExpenses, "Initial data");
            using (StreamWriter fr = new StreamWriter(Cfr, true))
            {
                fr.WriteLine(); fr.WriteLine("Results"); fr.WriteLine();
                fr.WriteLine("Total expenditure: {0,5:c2}.", // C# decimal formatting flag
                TotalExpenditures(familyExpenses));
                //decimal totalExpenditure = TotalExpenditures(familyExpenses);
                //fr.WriteLine("Total expenditure: {0,5:c2}.", totalExpenditure);
                decimal husbandExpenditure = TotalExpendituresForFamilyMember(familyExpenses, "husband");
                decimal wifeExpenditure = TotalExpendituresForFamilyMember(familyExpenses, "wife");

                fr.WriteLine("Husband's expenditure: {0,5:c2}.", husbandExpenditure);
                fr.WriteLine("Wife's expenditure: {0,5:c2}.", wifeExpenditure);
            }
            ExpenseContainer WeekExpenses = new ExpenseContainer();
            ExpensesInWeek(familyExpenses, WeekExpenses);
            PrintExpenses(Cfr, "Expenses in week",
            " --------------------------------\r\n" +
            " Week No. Expenses \r\n" +
            " -------------------------------- ",
            WeekExpenses);

            using (StreamWriter fr = new StreamWriter(Cfr, true))
            {
                fr.WriteLine("Tuesday expenses: {0,5:c2}.",
                ExpensesForWeekDayX(familyExpenses, 2)); // Tuesday
                fr.WriteLine("Saturday expenses: {0,5:c2}.",
                ExpensesForWeekDayX(familyExpenses, 6)); // Saturday
                int week; int day;
                Person p;
                WeekDayMaxExpenditure(familyExpenses, out week, out day);
                fr.Write("Max expenditure is in {0} week and {1} day.", week, day);
                p = familyExpenses.Get(week - 1, day - 1);
                fr.WriteLine(" Money was spent by {0}: {1,5:c2}.", p.GetFamilyMember(),
                p.GetExpenses());
                fr.WriteLine();
            }
            PrintExpensesForAllDays(Cfr, familyExpenses);






        }
        static void Read(string fd, ref Matrix familyExpenses)
        {
            int nn, mm; decimal expenses;
            string line, name;
            Person person;
            using (StreamReader reader = new StreamReader(fd))
            {
                line = reader.ReadLine();
                string[] parts;
                nn = int.Parse(line);
                line = reader.ReadLine();
                mm = int.Parse(line);
                familyExpenses.n = nn;
                familyExpenses.m = mm;
                for (int i = 0; i < nn; i++)
                {
                    line = reader.ReadLine();
                    parts = line.Split(';');
                    for (int j = 0; j < mm; j++)
                    {
                        name = parts[2 * j];
                        expenses = decimal.Parse(parts[2 * j + 1]);
                        person = new Person(name, expenses);
                        familyExpenses.Set(i, j, person);
                    }
                }
            }
        }

        /// <summary>
        /// Prints data of 2D container of objects to a separate file
        /// </summary>
        /// <param name="fv">Result text file name</param>
        /// <param name="familyExpenses">2D container data of family expenses</param>
        /// <param name="header">Label (note) above table</param>
        static void Print(string fv, Matrix familyExpenses, string header)
        {
            Person person;
            using (StreamWriter fr = new StreamWriter(fv, true))
            {
                fr.WriteLine(header);
                fr.WriteLine();
                fr.WriteLine("Number of weeks {0}", familyExpenses.n);
                fr.WriteLine("Number of days {0}", familyExpenses.m);
                fr.WriteLine();
                for (int j = 0; j < familyExpenses.m; j++)
                    fr.Write("{0,10}-day ", j + 1);
                fr.WriteLine();
                for (int i = 0; i < familyExpenses.n; i++)
                {
                    for (int j = 0; j < familyExpenses.m; j++)
                    {
                        person = familyExpenses.Get(i, j);
                        fr.Write("{0,8} {1,6:f2} ", person.GetFamilyMember(),
                       person.GetExpenses());
                    }
                    fr.WriteLine();
                }
            }
        }

        /// <summary>
        /// Calculates total expenditure of family
        /// </summary>
        /// <param name="A">2D container data of family expense</param>
        /// <returns>Total expenditure money value</returns>
        static decimal TotalExpenditures(Matrix familyExpenses)
        {
            Person person;
            decimal sum = 0;
            for (int i = 0; i < familyExpenses.n; i++)
                for (int j = 0; j < familyExpenses.m; j++)
                {
                    person = familyExpenses.Get(i, j);
                    sum = sum + person.GetExpenses();
                }
            return sum; // C# data type for currencies
        }
        static decimal TotalExpendituresForFamilyMember(Matrix familyExpenses, string familyMember)
        {
            decimal sum = 0;
            for (int i = 0; i < familyExpenses.n; i++)
            {
                for (int j = 0; j < familyExpenses.m; j++)
                {
                    Person person = familyExpenses.Get(i, j);
                    if (person.GetFamilyMember() == familyMember)
                    {
                        sum += person.GetExpenses();
                    }
                }
            }
            return sum;
        }

        /// <summary>
        /// Calculates family expenses for each week
        /// </summary>
        /// <param name="familyExpenses">2D container data of family expenses</param>
        /// <param name="Expenses">1D container of expenses (results)</param>
        static void ExpensesInWeek(Matrix familyExpenses, ExpenseContainer Expenses)
        {
            for (int i = 0; i < familyExpenses.n; i++)
            {
                decimal sum = 0;
                for (int j = 0; j < familyExpenses.m; j++)
                {
                    Person x = familyExpenses.Get(i, j);
                    sum = sum + x.GetExpenses();
                }
                // Create expense and add it to 1D container
                Expense expense = new Expense(i + 1, sum);
                Expenses.Add(expense);
            }
        }

        /// <summary>
        /// Prints contents of expenses to file fv using table format
        /// </summary>
        /// <param name="fv">Result file name</param>
        /// <param name="note">Label above table</param>
        /// <param name="header">Table header information</param>
        /// <param name="Expenses">1D container of expenses</param>
        static void PrintExpenses(string fv, string note, string header,
        ExpenseContainer Expenses)
        {
            using (StreamWriter fr = new StreamWriter(fv, true))
            {
                fr.WriteLine(note);
                fr.WriteLine(header);
                for (int i = 0; i < Expenses.N; i++)
                {
                    Expense expense = Expenses.Get(i);
                    fr.WriteLine(expense.ToString());
                }
                fr.WriteLine("--------------------------------");
            }
        }

        /// <summary>
        /// Calculate how many expenses did a family have for indicated day of the week
        /// </summary>
        /// <param name="familyExpenses">2D container data of family expenses</param>
        /// <param name="x">Targeted day number (e.g. 1 is Monday, 2 is Tuesday etc.)</param>
        /// <returns>Family expenses for indicated day</returns>
        static decimal ExpensesForWeekDayX(Matrix familyExpenses, int x)
        {
            decimal sum = 0;
            for (int i = 0; i < familyExpenses.n; i++)
            {
                Person p = familyExpenses.Get(i, x - 1);
                sum = sum + p.GetExpenses();
            }
            return sum;
        }

        static void WeekDayMaxExpenditure(Matrix familyExpenses, out int RowNo, out int ColNo)
        {
            RowNo = -1;
            ColNo = -1;
            decimal max = 0;
            for (int i = 0; i < familyExpenses.n; i++)
            {
                for (int j = 0; j < familyExpenses.m; j++)
                {
                    decimal x = familyExpenses.Get(i, j).GetExpenses();
                    if (x > max)
                    {
                        max = x;
                        RowNo = i + 1;
                        ColNo = j + 1;
                    }
                }
            }
        }

        static void PrintExpensesForAllDays(string fv, Matrix familyExpenses)
        {
            using (StreamWriter fr = new StreamWriter(fv, true))
            {
                fr.WriteLine("Family expenditures for each day:");

                for (int day = 1; day <= familyExpenses.m; day++)
                {
                    decimal expenses = ExpensesForWeekDayX(familyExpenses, day);
                    fr.WriteLine("Day {0}: {1,5:c2}.", day, expenses);
                }

                fr.WriteLine();
            }
        }




    }
}
