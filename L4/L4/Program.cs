//Task
//Data about prepared subscriptions for journals is given in text file L4_10.txt.
//Subscribed journal number and number of month day data are indicated in the first line of a text file.
//Data for journals is given in the following lines of a text file: title, monthly price, bank name, account number, returned percentage part to subscription collector.
//Information about each journal subscription process is given below: journals(rows), number of ordered journals (columns).
//Store initial data to complex (1D and 2D) container.
//Calculate how many and which journals were ordered in month.
//Determine which journal is the least successful i.e. ordered least times.
//Create an order list for each bank to transfer money to the journal (execute data grouping operation).
//Calculate which journal will earn the most money. If multiple such journals exist, find them all (create a new container object).

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Runtime.Remoting.Lifetime;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace L4
{

    internal class Matrix
    {
        private JournalSubscription[] journalSubscriptions; // 1D container for journal subscriptions
        private int[,] orderedJournals; // 2D container for the number of ordered journals

        public int NumberOfJournals { get; set; } // number of rows (journals)
        public int NumberOfMonths { get; set; } // number of columns (months)

        // Default constructor (value initialization)
        public Matrix(int numberOfJournals, int numberOfMonths)
        {
            NumberOfJournals = numberOfJournals;
            NumberOfMonths = numberOfMonths;
            journalSubscriptions = new JournalSubscription[numberOfJournals];
            orderedJournals = new int[numberOfJournals, numberOfMonths];
        }

        /// <summary>
        /// Set value to 1D container (journal subscriptions)
        /// </summary>
        /// <param name="index"></param>
        /// <param name="subscription"></param>
        public void SetJournalSubscription(int index, JournalSubscription subscription)
        {
            journalSubscriptions[index] = subscription;
        }

        /// <summary>
        /// Get value from 1D container (journal subscriptions)
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public JournalSubscription GetJournalSubscription(int index)
        {
            return journalSubscriptions[index];
        }


        /// <summary>
        /// Set value to 2D container (ordered journals)
        /// </summary>
        /// <param name="journalIndex"></param>
        /// <param name="monthIndex"></param>
        /// <param name="value"></param>
        public void SetOrderedJournals(int journalIndex, int monthIndex, int value)
        {
            orderedJournals[journalIndex, monthIndex] = value;
        }

        /// <summary>
        /// Get value from 2D container (ordered journals)
        /// </summary>
        /// <param name="journalIndex"></param>
        /// <param name="monthIndex"></param>
        /// <returns></returns>
        public int GetOrderedJournals(int journalIndex, int monthIndex)
        {
            return orderedJournals[journalIndex, monthIndex];
        }

        /// <summary>
        /// Calculate total ordered journals for a journal
        /// </summary>
        /// <param name="journalIndex"></param>
        /// <returns></returns>
        public int CalculateTotalOrderedJournals(int journalIndex)
        {
            int totalOrderedJournals = 0;
            for (int j = 0; j < NumberOfMonths; j++)
            {
                totalOrderedJournals += orderedJournals[journalIndex, j];
            }
            return totalOrderedJournals;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            StringBuilder result = new StringBuilder();
            for (int i = 0; i < NumberOfJournals; i++)
            {
                JournalSubscription subscription = journalSubscriptions[i];
                result.AppendFormat($"| {subscription.Title,-20} | {subscription.MonthlyPrice,-15:F2} | {subscription.BankName,-15} | {subscription.AccountNumber,-15} | {subscription.ReturnedPercentage,-15:F2} |");

                StringBuilder orderedJournalsRow = new StringBuilder();
                for (int j = 0; j < NumberOfMonths; j++)
                {
                    orderedJournalsRow.AppendFormat(" {0,-5}|", orderedJournals[i, j]);
                }

                result.Append(orderedJournalsRow.ToString());
                result.AppendLine();
            }
            return result.ToString();
        }
    }


    internal class JournalSubscription
    {
        private string title;
        private double monthlyPrice;
        private string bankName;
        private string accountNumber;
        private double returnedPercentage;
        private int[] orderedJournals; // Assuming there are 4 months, adjust accordingly

        public JournalSubscription(string title, double monthlyPrice, string bankName, string accountNumber, double returnedPercentage)
        {
            this.title = title;
            this.monthlyPrice = monthlyPrice;
            this.bankName = bankName;
            this.accountNumber = accountNumber;
            this.returnedPercentage = returnedPercentage;
            orderedJournals = new int[4]; // Assuming there are 4 months, adjust accordingly
        }
        /// <summary>
        /// Returns the title
        /// </summary>
        /// <returns></returns>
        public string GetTitle() { return title; }
        /// <summary>
        /// Returns the MonthlyPrice
        /// </summary>
        /// <returns></returns>
        public string GetMonthlyPrice() { return title; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetBankName() { return title; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetAccountNumber() { return title; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetReturnedPercentage() { return title; }
        /// <summary>
        /// 
        /// </summary>
        public string Title { get { return title; } }
        /// <summary>
        /// 
        /// </summary>

        public double MonthlyPrice { get { return monthlyPrice; } }
        /// <summary>
        /// 
        /// </summary>

        public string BankName { get { return bankName; } }
        /// <summary>
        /// 
        /// </summary>

        public string AccountNumber { get { return accountNumber; } }
        /// <summary>
        /// 
        /// </summary>

        public double ReturnedPercentage { get { return returnedPercentage; } }

        /// <summary>
        /// Get or set the number of ordered journals for a specific month
        /// </summary>
        /// <param name="month"></param>
        /// <returns></returns>
        public int this[int month]
        {
            get { return orderedJournals[month]; }
            set { orderedJournals[month] = value; }
        }
    }


    internal class Program
    {
        const string fd = "L4_10.txt";
        const string Cfr = "Results.txt";
        static void Main()
        {
            if(File.Exists(Cfr))
                File.Delete(Cfr);
            int numJournals, numMonths;
            Matrix journalsMatrix;
            int[] orderedJournals;
            JournalSubscription[] journalSubscriptions;
            Matrix j = ReadData(fd, out numJournals, out numMonths);
            if (j != null)
            {
                PrintData(j);
            }
            else
            {
                Console.WriteLine("Error");
            }
            using (StreamWriter writer = new StreamWriter(Cfr,true))
            {
                for (int i = 0; i < numJournals; i++)
                {
                    JournalSubscription y = j.GetJournalSubscription(i);
                    writer.Write(y.GetTitle());
                    writer.Write(" - ");
                    writer.WriteLine(j.CalculateTotalOrderedJournals(i));
                }
                    
            }
            //2
            int leastSuccessfulJournalIndex = 0;
            int minTotalOrderedJournals = int.MaxValue;
            Task2(j, out leastSuccessfulJournalIndex, out minTotalOrderedJournals);
            JournalSubscription leastSuccessful = j.GetJournalSubscription(leastSuccessfulJournalIndex);
            using (StreamWriter writer = new StreamWriter(Cfr, true))
            {
                writer.WriteLine($"The least successful journal is '{leastSuccessful.Title}' with {minTotalOrderedJournals} total ordered journals.");
            }
            //3
            GenerateOrderList(j, numJournals);
            //4
            FindMostProfitableJournals(j, numJournals);
        }

        /// <summary>
        /// Read initial data
        /// </summary>
        /// <param name="filePath">name of the file with initial data</param>
        /// <param name="numJournals">number of journals</param>
        /// <param name="numMonths">number of month day </param>
        /// <returns></returns>
        static Matrix ReadData(string filePath, out int numJournals, out int numMonths)
        {
            numJournals = 0;
            numMonths = 0;

            using (StreamReader reader = new StreamReader(filePath))
            {
                // Read header information
                string[] header = reader.ReadLine().Split(',');
                numJournals = int.Parse(header[0]);
                numMonths = int.Parse(header[1]);

                // Create a matrix to store journal subscription data
                Matrix matrix = new Matrix(numJournals, numMonths);

                // Read journal subscription data
                for (int i = 0; i < numJournals; i++)
                {
                    string[] journalData = reader.ReadLine().Split(',');
                    JournalSubscription journalSubscription = new JournalSubscription(
                        journalData[0],
                        double.Parse(journalData[1], CultureInfo.InvariantCulture),
                        journalData[2], journalData[3],
                        double.Parse(journalData[4], CultureInfo.InvariantCulture)
                        );


                    matrix.SetJournalSubscription(i, journalSubscription);
                }
                for (int i = 0; i < numMonths; i++)
                {
                    string line = reader.ReadLine();
                    // Check if the line is null (end of file)
                    if (line == null)
                    {
                        // Handle the end of the file or any other conditions
                        break;  // or return null; or continue; depending on your logic
                    }
                    string[] journalInfo = line.Split(',');
                    for (int j = 0; j < numMonths; j++)
                    {
                        matrix.SetOrderedJournals(i, j, int.Parse(journalInfo[j]));
                    }
                }
                return matrix;
            }
        }

        /// <summary>
        /// Print data to file
        /// </summary>
        /// <param name="matrix">Given matrix</param>
        static void PrintData(Matrix matrix)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(Cfr,true))
                {
                    // Print header
                    writer.WriteLine("|----------------------------------------------------------------------------------------------------------|");
                    writer.WriteLine($"| {"Name",-20} | {"Year of Birth",-15} | {"Height",-10} | {"Position",-15} |" +
                                     new string(' ', 40));
                    writer.WriteLine("|----------------------------------------------------------------------------------------------------------|");
                    // Print player data
                    for (int i = 0; i < matrix.NumberOfJournals; i++)
                    {
                        JournalSubscription x = matrix.GetJournalSubscription(i);

                        writer.Write($"| {x.GetTitle(),-20} | {x.GetMonthlyPrice(),-15} | {x.GetBankName(),-10:F2} | {x.GetAccountNumber(),-15} | {x.GetReturnedPercentage(), -15}");

                        // Print fouls data
                        for (int j = 0; j < matrix.NumberOfMonths; j++)
                        {
                            writer.Write($" {matrix.GetOrderedJournals(i, j),-5}|");
                        }

                        writer.WriteLine(); // Move to the next line for the next player
                    }
                    writer.WriteLine("|----------------------------------------------------------------------------------------------------------|");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing data to file: {ex.Message}");
            }
        }

        /// <summary>
        /// Determining which journal is the least successful i.e.ordered least times
        /// </summary>
        /// <param name="matrix">Given matrix</param>
        /// <param name="leastSuccessfulJournalIndex">Index of the least successful Journal</param>
        /// <param name="minTotalOrderedJournals">How many times this journal was ordered</param>
        static void Task2(Matrix matrix, out int leastSuccessfulJournalIndex,out int minTotalOrderedJournals)
        {
            leastSuccessfulJournalIndex = 0;
            minTotalOrderedJournals = int.MaxValue;
            for (int i = 0; i < matrix.NumberOfJournals;i++)
            {
                if(matrix.CalculateTotalOrderedJournals(i) < minTotalOrderedJournals)
                {
                    leastSuccessfulJournalIndex = i;
                    minTotalOrderedJournals = matrix.CalculateTotalOrderedJournals(i);
                }
            }
        }

        /// <summary>
        ///  Creating an order list for each bank to transfer money to the journal(execute data grouping operation)
        /// </summary>
        /// <param name="journalsMatrix">Given matrix</param>
        /// <param name="numJournals">Number of journals in this matrix(number of rows)</param>
        static void GenerateOrderList(Matrix journalsMatrix, int numJournals)
        {

            // Find unique bank names
            string[] uniqueBanks = GetUniqueBanks(journalsMatrix, numJournals);
            using (StreamWriter writer = new StreamWriter(Cfr, true))
            {
                // Iterate through each unique bank
                for (int i = 0; i < uniqueBanks.Length; i++)
                {
                    string bankName = uniqueBanks[i];
                    writer.WriteLine($"Bank: {bankName}");

                    // Create an ordered list for each journal in the bank
                    for (int j = 0; j < numJournals; j++)
                    {
                        JournalSubscription subscription = journalsMatrix.GetJournalSubscription(j);

                        if (subscription.BankName == bankName)
                        {
                            int totalAmountToTransfer = (int)(subscription.MonthlyPrice * journalsMatrix.NumberOfMonths);
                            writer.WriteLine($"Journal: {subscription.Title}, Total Amount to Transfer: {totalAmountToTransfer}");
                        }
                    }

                    writer.WriteLine();
                }
            }
            
        }

        /// <summary>
        /// Getting only unique banks
        /// </summary>
        /// <param name="matrix">Given matrix</param>
        /// <param name="numberOfJournals">Number of journals in this matrix(number of rows)</param>
        /// <returns></returns>
        static string[] GetUniqueBanks(Matrix matrix, int numberOfJournals)
        {
            string[] uniqueBanks = new string[numberOfJournals];
            int uniqueBankCount = 0;

            for (int i = 0; i < numberOfJournals; i++)
            {
                JournalSubscription x = matrix.GetJournalSubscription(i);
                string currentBank = x.BankName;

                // Check if the bank is already in the uniqueBanks array
                bool isUnique = true;
                for (int j = 0; j < uniqueBankCount; j++)
                {
                    if (uniqueBanks[j] == currentBank)
                    {
                        isUnique = false;
                        break;
                    }
                }

                // If the bank is unique, add it to the array
                if (isUnique)
                {
                    uniqueBanks[uniqueBankCount] = currentBank;
                    uniqueBankCount++;
                }
            }

            // Resize the array to the actual count of unique banks
            Array.Resize(ref uniqueBanks, uniqueBankCount);

            return uniqueBanks;
        }

        /// <summary>
        ///  Calculating which journals will earn the most money
        /// </summary>
        /// <param name="journalsMatrix">Given matrix</param>
        /// <param name="numJournals">Number of journals in this matrix(number of rows)</param>
        static void FindMostProfitableJournals(Matrix journalsMatrix, int numJournals)
        {
            double maxEarnings = double.MinValue;

            // Find the maximum earnings
            for (int i = 0; i < numJournals; i++)
            {
                JournalSubscription subscription = journalsMatrix.GetJournalSubscription(i);

                int totalOrderedJournals = journalsMatrix.CalculateTotalOrderedJournals(i);
                double earnings=subscription.MonthlyPrice * totalOrderedJournals * (1 - subscription.ReturnedPercentage);
                if (earnings > maxEarnings)
                {
                    maxEarnings = earnings;
                }
            }

            // Find journals with maximum earnings
            JournalSubscription[] journalSubscriptions = new JournalSubscription[numJournals];
            int numberofpofitable = 0;
            for (int i = 0; i < numJournals; i++)
            {
                JournalSubscription subscription = journalsMatrix.GetJournalSubscription(i);
                int totalOrderedJournals = journalsMatrix.CalculateTotalOrderedJournals(i);
                double earnings = subscription.MonthlyPrice * totalOrderedJournals * (1 - subscription.ReturnedPercentage);
                if (earnings == maxEarnings)
                {
                    journalSubscriptions[i] = subscription;
                    numberofpofitable++;
                }
            }

            // Display the result
            using (StreamWriter writer = new StreamWriter(Cfr, true))
            {
                writer.WriteLine("Most Profitable Journal(s):");
                for (int i = 0; i<numberofpofitable; i++)
                {
                    JournalSubscription x = journalSubscriptions[i];
                    writer.WriteLine($"Journal: {x.Title}, Earnings: {maxEarnings}");
                }
            }
            
        }





    }
}


