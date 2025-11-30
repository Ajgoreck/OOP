namespace Laboratory
{
    internal class Newspaper
    {
        private string city;
        private string name;
        private double price;

        /// <summary>
        /// Constructor with parameters
        /// </summary>
        /// <param name="year">new value for year</param>
        /// <param name="price">new value for price</param>
        public Newspaper(string city, string name, double price)
        {
            this.city = city;
            this.name = name;
            this.price = price;
        }
        /** Returns year */
        public string GetCity() { return city; }
        public string GetName() { return name; }
        public double GetPrice() { return price; }
    }
    internal class Program
    {
        const int CMaxSize = 100;
        const string CFd1 = "L1_101.txt";
        const string CFd2 = "L2_102.txt";
        const string CResults = "Results.txt";
        static void Main(string[] args)
        {
            Newspaper[] N1 = new Newspaper[CMaxSize];
            int n1;
            string newsstand1;

            Newspaper[] N2 = new Newspaper[CMaxSize];
            int n2;
            string newsstand2;
            Read(CFd1, N1, out n1, out newsstand1);
            Read(CFd2, N2, out n2, out newsstand2);
            //1
            string city = " ";
            string name = " ";
            double minprice = 10000;
            for (int i = 0; i < n1; i++)
            {
                Newspaper newspaper = N1[i];
                if (newspaper != null && newspaper.GetPrice() < minprice)
                {
                    minprice = newspaper.GetPrice();
                    city = newspaper.GetCity();
                    name = newspaper.GetName();
                }
            }
            Console.WriteLine(city);
            Console.WriteLine(name);
            Console.WriteLine(minprice);
            //2
            //int a = 0;
            //for (int i = 0; i < n1; i++)
            //{
            //    Newspaper newspaper = N1[i];
            //    if (newspaper != null && newspaper.GetCity() != city)
            //    {
            //        a=a+1;
            //    }
            //}
            //Console.WriteLine(a);
            // 3
            //    Console.WriteLine("Enter a price: ");
            //    double.TryParse(Console.ReadLine(), out double p);

            //    for (int i = 0; i < n1; i++)
            //    {
            //        Newspaper newspaper = N1[i];
            //        if (newspaper != null && newspaper.GetPrice() < p)
            //        {
            //            // Update the properties to uppercase
            //            N1[i] = new Newspaper(newspaper.GetCity().ToUpper(), newspaper.GetName().ToUpper(), newspaper.GetPrice());
            //        }
            //    }
            //    for (int i = 0; i < n2; i++)
            //    {
            //        Newspaper newspaper = N2[i];
            //        if (newspaper != null && newspaper.GetPrice() < p)
            //        {
            //            // Update the properties to uppercase
            //            N2[i] = new Newspaper(newspaper.GetCity().ToUpper(), newspaper.GetName().ToUpper(), newspaper.GetPrice());
            //        }
            //    }
            //    for (int i = 0; i < n1; i++)
            //    {
            //        Newspaper newspaper = N1[i];
            //        Console.WriteLine(newspaper.GetName);
            //    }

            //}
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
}