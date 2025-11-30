//---------------------------------------------------------------------------------------
// TASK: The several newspapers are sold in the newsstand. The data is given in text file L1_101.txt.
// The first line holds the name of the newsstand. The other lines contains information of the newspapers: city, title and price.
// Create a class Newspaper to store data for single newspaper. Create an array of Newspaper objects to store all data about given newspapers. Solve the following tasks:
// 1. Find which newspaper is the cheapest. If multiple cheapest newspapers exist, display all
//    information about the first one
// 2. How many newspapers have a different city than the cheapest newspaper?
// Extend the program to calculate for two separate newsstands. The data of the newsstands is kept in separate files.
// The second file is named L1_102.txt.
// 3. Update city and title to all uppercase letters for newspapers with price lower than p (value entered
//    from keyboard). Display contents of both collections after update procedure
// 4. Find which newsstand sells the cheapest newspaper. If multiple such newsstands are found, display
//    the names of both newsstands.
// 5. Create a new collection (deep copy) of newspapers from both lists, which have a different city than C(entered from keyboard).

using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices;

namespace Laboratory
{       
    class Newspaper
    {
        private string city;
        private string name;
        private double price;

        /// <summary>
        /// Constructor with parameters
        /// </summary>
        /// <param name="city">new value for city</param>
        /// <param name="name">new value for name</param>
        /// <param name="price">new value for price</param>
        public Newspaper(string city, string name, double price)
        {
            this.city = city;
            this.name = name;
            this.price = price;
        }
        /// <summary>
        /// Returns newspaper's city
        /// </summary>
        /// <returns>city</returns>
        public string GetCity() { return city; }
        /// <summary>
        /// Returns newspaper's name
        /// </summary>
        /// <returns>name</returns>
        public string GetName() { return name; }
        /// <summary>
        /// Returns newspaper price
        /// </summary>
        /// <returns>price</returns>
        public double GetPrice() { return price; }
    }
    /// <summary>
    /// Primary class to execute required calculations tasks
    /// </summary>
    internal class Program
    {
        const int CMaxSize = 100;  // Maximum number of newspapers
        const string CFd1 = "L1_101.txt"; // Filename for input 1st data text file
        const string CFd2 = "L1_102.txt"; // Filename for input 2nd data text file
        const string CResults = "Results.txt"; // Filename for result text file
        static void Main(string[] args)
        {
            Newspaper[] N1 = new Newspaper[CMaxSize]; // 1st Object collection to store newspaper data
            int n1;                                   // Number of newspapers
            string newsstand1;                        // Name of newsstand

            Newspaper[] N2 = new Newspaper[CMaxSize]; // 2nd Object collection to store newspaper data
            int n2;                                   // Number of newspapers
            string newsstand2;                        // Name of newsstand

            Read(CFd1, N1, out n1, out newsstand1);
            Read(CFd2, N2, out n2, out newsstand2);

            using (StreamWriter writer = new StreamWriter(CResults))
            {
                // Writing the initial data for newsstand 1
                writer.WriteLine("Initial data for 1 newsstand");
                writer.WriteLine("-------------------------------------");
                writer.WriteLine("| City      | Name  | Price     |");
                writer.WriteLine("-------------------------------------");
                for (int i = 0; i < n1; i++)
                {
                    writer.WriteLine("| {0,-13} | {1,6:C2} | {2,6:C2} |", N1[i].GetCity(), N1[i].GetName(), N1[i].GetPrice());
                }
                writer.WriteLine("--------------------------------------");
                writer.WriteLine();

                // Writing the initial data for newsstand 2
                writer.WriteLine("Initial data for 2 newsstand");
                writer.WriteLine("-------------------------------------");
                writer.WriteLine("| City      | Name  | Price     |");
                writer.WriteLine("-------------------------------------");
                for (int i = 0; i < n2; i++)
                {
                    writer.WriteLine("| {0,-13} | {1,6:C2} | {2,6:C2} |", N2[i].GetCity(), N2[i].GetName(), N2[i].GetPrice());
                }
                writer.WriteLine("--------------------------------------");
                writer.WriteLine();
                // Task 1: Find the cheapest newspaper
                writer.WriteLine("Task1: The cheapest newspaper: " + CheapestNewspaper(N1));
                // Task 2
                writer.WriteLine("Task2: Number of newspapers which have a different city than the cheapest newspaper: " + NumberOfDifferent(N1));
                // Task 3
                Task3(N1, N2);
                writer.WriteLine("Task 3");
                writer.WriteLine("1st newsstand");
                writer.WriteLine("-------------------------------------");
                writer.WriteLine("| City      | Name  | Price     |");
                writer.WriteLine("-------------------------------------");
                for (int i = 0; i < n1; i++)
                {
                    writer.WriteLine("| {0,-13} | {1,6:C2} | {2,6:C2} |", N1[i].GetCity(), N1[i].GetName(), N1[i].GetPrice());
                }
                writer.WriteLine("--------------------------------------");
                writer.WriteLine();

                writer.WriteLine("2nd newsstand");
                writer.WriteLine("-------------------------------------");
                writer.WriteLine("| City      | Name  | Price     |");
                writer.WriteLine("-------------------------------------");
                for (int i = 0; i < n2; i++)
                {
                    writer.WriteLine("| {0,-13} | {1,6:C2} | {2,6:C2} |", N2[i].GetCity(), N2[i].GetName(), N2[i].GetPrice());
                }
                writer.WriteLine("--------------------------------------");
                writer.WriteLine();
                Read(CFd1, N1, out n1, out newsstand1);
                Read(CFd2, N2, out n2, out newsstand2);
                //Task 4
                writer.WriteLine("Task 4");
                if (MinPrice1 (N1, newsstand1) < MinPrice2(N2, newsstand2))
                {
                    writer.Write(newsstand1);
                    writer.WriteLine(" sells the cheapest newspaper");
                }
                else
                {
                    if (MinPrice1(N1, newsstand1) == MinPrice2(N2, newsstand2))
                    {
                        writer.Write(newsstand1);
                        writer.Write(" and ");
                        writer.Write(newsstand2);
                        writer.WriteLine(" sells the cheapest newspaper");
                    }
                    else
                    {
                        writer.Write(newsstand2);
                        writer.WriteLine(" sells the cheapest newspaper"); 
                    }
                }
                //Task 5
                writer.WriteLine("Task 5");
                Newspaper[] N3 = new Newspaper[CMaxSize];
                Task5(N1, N2, N3);
                writer.WriteLine("Newspapers which have different city");
                writer.WriteLine("-------------------------------------");
                writer.WriteLine("| City      | Name  | Price     |");
                writer.WriteLine("-------------------------------------");
                for (int i = 0; i < N3.Length; i++)
                {
                    writer.WriteLine("| {0,-13} | {1,6:C2} | {2,6:C2} |", N3[i].GetCity(), N3[i].GetName(), N3[i].GetPrice());
                }
                writer.WriteLine("--------------------------------------");
                writer.WriteLine();
            }
        }

        /// <summary>
        /// Calculates the cheapest newspaper in the 1st Object collection
        /// </summary>
        /// <param name="N1">Object collection to store 1st Newspaper data</param>
        /// <returns>Name of newspaper with the cheapest price</returns>
        static string CheapestNewspaper(Newspaper[] N1)
        {
            string name = " ";
            double minprice = 10000;
            for (int i = 0; i < N1.Length; i++)
            {
                Newspaper newspaper = N1[i];
                if (newspaper != null && newspaper.GetPrice() < minprice)
                {
                    minprice = newspaper.GetPrice();
                    name = newspaper.GetName();
                }
            }
            return name;
        }

        // <summary>
        /// Calculates the number of newspapers which have a different city than the cheapest newspaper in the 1st Object collection
        /// </summary>
        /// <param name="N1">Object collection to store 1st Newspaper data</param>
        /// <returns> number of newspapers have a different city than the cheapest newspaper</returns>
        static double NumberOfDifferent(Newspaper[] N1)
        {
            string city = " ";
            double minprice = 10000;
            for (int i = 0; i < N1.Length; i++)
            {
                Newspaper newspaper = N1[i];
                if (newspaper != null && newspaper.GetPrice() < minprice)
                {
                    minprice = newspaper.GetPrice();
                    city = newspaper.GetCity();
                }
            }
            double a = 0;
            for (int i = 0; i < N1.Length; i++)
            {
                Newspaper newspaper = N1[i];
                if (newspaper != null && newspaper.GetCity() != city)
                {
                    a = a + 1;
                }
            }
            return a;
        }

        /// <summary>
        /// Updates cities and names of newspapers to all capital letters for newspapers with prices below p(enter from keyboard) 
        /// </summary>
        /// <param name="N1">Object collection to store 1st newspaper data</param>
        /// <param name="N2">Object collection to store 2nd newspaper data</param>
        static void Task3(Newspaper[] N1, Newspaper[] N2)
        {
            Console.WriteLine("Enter a price: ");
            double.TryParse(Console.ReadLine(), out double p);

            for (int i = 0; i < N1.Length; i++)
            {
                Newspaper newspaper = N1[i];
                if (newspaper != null && newspaper.GetPrice() < p)
                {
                    N1[i] = new Newspaper(newspaper.GetCity().ToUpper(), newspaper.GetName().ToUpper(), newspaper.GetPrice());
                }
            }
            for (int i = 0; i < N2.Length; i++)
            {
                Newspaper newspaper = N2[i];
                if (newspaper != null && newspaper.GetPrice() < p)
                {
                    N2[i] = new Newspaper(newspaper.GetCity().ToUpper(), newspaper.GetName().ToUpper(), newspaper.GetPrice());
                }
            }
        }

        /// <summary>
        /// Calculates the price of the cheapest newspaper in 1st collection
        /// </summary>
        /// <param name="N1">Object collection to store 1st Newspaper data</param>
        /// <param name="newsstand1">Name of 1st newsstand</param>
        /// <returns>The lowest price of newspaper in 1st collection</returns>
        static double MinPrice1(Newspaper[] N1, string newsstand1)
        {
            string newsstand11 = " ";
            double minprice1 = 10000;
            for (int i = 0; i < newsstand1.Length; i++)
            {
                Newspaper newspaper = N1[i];
                if (newspaper != null && newspaper.GetPrice() <= minprice1)
                {
                    newsstand11 = newsstand1;
                    minprice1 = newspaper.GetPrice();
                }
            }
            return minprice1;
        }

        /// <summary>
        /// Calculates the price of the cheapest newspaper in 2nd collection
        /// </summary>
        /// <param name="N2">Object collection to store 2nd Newspaper data</param>
        /// <param name="newsstand2">Name of 2nd newsstand</param>
        /// <returns>The lowest price of newspaper in 2nd collection</returns>
        static double MinPrice2(Newspaper[] N2, string newsstand2)
        {
            string newsstand21 = " ";
            double minprice2 = 10000;
            for (int i = 0; i < N2.Length; i++)
            {
                Newspaper newspaper = N2[i];
                if (newspaper != null && newspaper.GetPrice() <= minprice2)
                {
                    newsstand21 = newsstand2;
                    minprice2 = newspaper.GetPrice();
                }
            }
            return minprice2;
        }

        /// <summary>
        /// Creates new object collection without newspapers from city that is entered from the keyboard
        /// </summary>
        /// <param name="N1">Object collection to store 1st newspaper data</param>
        /// <param name="N2">Object collection to store 2nd newspaper data</param>
        /// <param name="N3">Created (new) object collection</param>
        static void Task5(Newspaper[] N1, Newspaper[] N2, Newspaper[] N3)
        {
            Console.WriteLine("Enter the city");
            string C = Console.ReadLine();
            int n3 = 0;
            for (int i = 0; i < N1.Length; i++)
            {
                Newspaper newspaper = N1[i];
                if (newspaper != null && newspaper.GetCity() != C)
                {
                    N3[n3] = newspaper;
                    n3 = n3 + 1;
                }
            }
            for (int i = 0; i < N2.Length; i++)
            {
                Newspaper newspaper = N2[i];
                if (newspaper != null && newspaper.GetCity() != C)
                {
                    N3[n3] = newspaper;
                    n3 = n3 + 1;
                }
            }
        }
        /// <summary>
        /// Reads data from intial data textfile to object collection
        /// </summary>
        /// <param name="fv">Filename for input data text file</param>
        /// <param name="Newspaper">Object collection to store newspaper data</param>
        /// <param name="n">Number of students</param>
        /// <param name="newsstand">Name of newsstand</param>
        static void Read(string fv, Newspaper[] N, out int n, out string newsstand)
        {
                string city;
                string title;
                double price;
                using (StreamReader reader = new StreamReader(fv))
                {
                    string line;
                    line = reader.ReadLine();
                    newsstand = line;
                    string[] parts;
                    line = reader.ReadLine();
                    n = int.Parse(line);
                    for (int i = 0; i < n; i++)
                    {
                        line = reader.ReadLine();
                        parts = line.Split(';');
                        city = parts[0];
                        title = parts[1];
                        price = double.Parse(parts[2]);
                        N[i] = new Newspaper(city, title, price);
                    }
                }
        }
    }
}
