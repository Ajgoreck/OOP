namespace P3.ObjectCollection.TwoRentalPoints
{
    internal class Program
    {
        const int CMaxSize = 100;
        const string CFd1 = "RentalPoint1.txt";
        const string CFd2 = "RentalPoint2.txt";
        const string CResults = "Results.txt";

        static void Main(string[] args)
        {
            if (File.Exists(CResults))
                File.Delete(CResults);
            // 1 - st rental point bicycle data
            Bicycle[] B1 = new Bicycle[CMaxSize]; // bicycle data – objet collection
            int n1; // number of bicycles
            string rentalPoint1; // name of first rental point

            // 2 - nd rental point bicycle data
            Bicycle[] B2 = new Bicycle[CMaxSize]; // bicycle data – objet collection
            int n2; // number of bicycles
            string rentalPoint2; // name of second rental point
                                 // Read initial data
            Bicycle[] B3 = new Bicycle[CMaxSize];
            int n3 = 0;

            Read(CFd1, B1, out n1, out rentalPoint1);
            Read(CFd2, B2, out n2, out rentalPoint2);
            PrintToTextFile(CResults, "Initial data: ", rentalPoint1, B1, n1); 
            PrintToTextFile(CResults, "Initial data: ", rentalPoint2, B2, n2);

            Bicycle mostExpensive1 = MostExpensive(B1, n1);
            Bicycle mostExpensive2 = MostExpensive(B2, n2);
            double maxPrice = 0; 
            foreach (var bike in B1)
            {
                if (bike != null && bike.GetPrice() > maxPrice)
                {
                    maxPrice = bike.GetPrice();
                }
            }
            foreach (var bike in B2)
            {
                if (bike != null && bike.GetPrice() > maxPrice)
                {
                    maxPrice = bike.GetPrice();
                }
            }
            foreach (var bike in B1)
            {
                if (bike != null && bike.GetPrice() == maxPrice)
                {
                    B3[n3++] = bike;
                }
            }
            foreach (var bike in B2)
            {
                if (bike != null && bike.GetPrice() == maxPrice)
                {
                    B3[n3++] = bike;
                }
            }
            using (StreamWriter fr = new StreamWriter(CResults, true))
            {
                fr.WriteLine("Most expensive bicycle from both rental points:");
                fr.WriteLine("--------------------------------------------");
                fr.WriteLine("| Model | Year | Price | Rental Point |");
                fr.WriteLine("--------------------------------------------");
                foreach (var bike in B3)
                {
                    fr.WriteLine("| {0,12} | {1,4:d} | {2,8:f2} | {3,12} |",
                        bike.GetBikeModel(),
                        bike.GetYear(),
                        bike.GetPrice(),
                        B1.Contains(bike) ? rentalPoint1 : rentalPoint2);
                }
                fr.WriteLine("--------------------------------------------");
            }
            //
            //int ind1 = Oldest(B1, n1);
            //int ind2 = Oldest(B2, n2);
            //using (StreamWriter fr = new StreamWriter(CResults, true))
            //{
            //    if (B1[ind1].GetYear() < B2[ind2].GetYear())
            //        fr.WriteLine("Oldest bike is in rental point: {0} ", rentalPoint1);
            //    else fr.WriteLine("Oldest bike is in rental point: {0} ", rentalPoint2);
            //}
            // Print initial to console
            //Bicycle[] R = new Bicycle[CMaxSize];
            //int nr = 0;
            //CreateCollection(B1, n1, R, ref nr);
            //CreateCollection(B2, n2, R, ref nr);
            //PrintToTextFile(CResults, "Bicycles from both rental points: ", "", R, nr);


            //using (StreamWriter fr = new StreamWriter(CResults, true))
            //{
            //   Bicycle mostExpensive1 = MostExpensive(B1, n1);
            //   fr.WriteLine("Most expensive in rental point: {0,12}\n Model: {1}\n Year: {2}\n Price: {3}\n",
            //   rentalPoint1,
            //  mostExpensive1.GetBikeModel(),
            //   mostExpensive1.GetYear(),
            //   mostExpensive1.GetPrice());
            //    Bicycle mostExpensive2 = MostExpensive(B2, n2);
            //    fr.WriteLine("Most expensive in rental point: {0,12}\n Model: {1}\n Year: {2}\n Price: {3}\n",
            //    rentalPoint2,
            //   mostExpensive2.GetBikeModel(),
            //   mostExpensive2.GetYear(),
            //    mostExpensive2.GetPrice());
            //}

            // Print average
            //double average1 = Average(B1, n1);
            //double average2 = Average(B2, n2);
            //double totalAverage = (average1 + average2) / 2;
            //using (StreamWriter fr = new StreamWriter(CResults, true))
            //{
            //    fr.WriteLine("Average price for bicycles in rental point: {0} is {1,6:f2}",
            //    rentalPoint1, average1);
            //    fr.WriteLine("Average price for bicycles in rental point: {0} is {1,6:f2}",
            //    rentalPoint2, average2);
            //    fr.WriteLine("Total average price for bicyclec (both rental points): {0,6:f2}",
            //    totalAverage);
            //}
        }

        static void PrintToTextFile(string file, string header, string rentalPoint, Bicycle[] B, int n)
        {
            using (StreamWriter writer = new StreamWriter(file, true)) // append mode is true
            {
                writer.Write(header);
                writer.WriteLine(rentalPoint);
                writer.WriteLine("--------------------------------------------");
                writer.WriteLine("| Model | Num | Year | Price |");
                writer.WriteLine("--------------------------------------------");
                for (int i = 0; i < n; i++)
                {
                    writer.WriteLine("| {0,12} | {1,4:d} | {2,5:d} | {3, 8:f2} |",
                    B[i].GetBikeModel(),
                    B[i].GetNUmberOfBIkes(),
                    B[i].GetYear(),
                   B[i].GetPrice());
                }
                writer.WriteLine("--------------------------------------------");
                writer.WriteLine();
            }
        }

        //static void Print(string header, string rentalPoint, Bicycle[] B, int n)
        //{
        //    Console.Write(header); 
        //    Console.WriteLine(rentalPoint); 
        //    Console.WriteLine("--------------------------------------------");
        //    Console.WriteLine("|      Model   |  Num  |  Year  |  Price   |");
        //    Console.WriteLine("--------------------------------------------"); 
        //    for (int i = 0; i < n; i++) { Console.WriteLine("| {0,12} | {1,4:d}  | {2,5:d}  | {3, 8:f2} |", B[i].GetBikeModel(), B[i].GetNUmberOfBIkes(), B[i].GetYear(), B[i].GetPrice()); }
        //    Console.WriteLine("--------------------------------------------"); 
        //    Console.WriteLine();
        //}

        /// <summary>
        /// Check if bicycle with model exists in object collection
        /// </summary>
        /// <param name="B">bicycle data</param>
        /// <param name="n">number of bicycles</param>
        /// <param name="model">model name for bicycle</param>
        /// <param name="year">production year for bicycle</param>
        /// <returns>index of found bicycle (-1 if not found)</returns>
        //static int ModelExists(Bicycle[] B, int n, string model, int year)
        //{
        //    for (int i = 0; i < n; i++)
        //        if (B[i].GetBikeModel() == model && B[i].GetYear() == year) return i;
        //    return -1;
        //}

        /// <summary>
        /// Object collection is extended with data from other object collection
        /// If a bicycle in collection B with the same model exists in collection R
        /// then number of bicycles is incremented, otherwise a new element is added
        /// </summary>
        /// <param name="B">initial bicycle data</param>
        /// <param name="n">number of bicycles (collection B)</param>
        /// <param name="R">result bicycle data (new collection)</param>
        /// <param name="nr">number of bicycles (collection R)</param>
        //static void CreateCollection(Bicycle[] B, int n, Bicycle[] R, ref int nr)
        //{
        //    int k;
        //    for (int i = 0; i < n; i++)
        //    {
        //        k = ModelExists(R, nr, B[i].GetBikeModel(), B[i].GetYear());
        //        if (k >= 0)
        //            R[k].Increment(B[i].GetNUmberOfBIkes()); // increment the number
        //        else
        //        {
        //            R[nr] = B[i]; // add element to object collection
        //            nr++;
        //        }
        //    }
        //}

        /// <summary>
        /// Finds first most expensive bicycle in object colelction B(n)
        /// </summary>
        /// <param name="B">bicycle data</param>
        /// <param name="n">number of bicycles</param>
        /// <returns>most expensive bicycle object</returns>
        static Bicycle MostExpensive(Bicycle[] B, int n)
        {
            Bicycle mostExpensive = B[0];
            for (int i = 0; i < n; i++)
            {
                if (B[i].GetPrice() > mostExpensive.GetPrice())
                {
                    mostExpensive = B[i];
                }
            }
            return mostExpensive;
        }

        /// <summary>
        /// Find average price of bicycles in object collection
        /// </summary>
        /// <param name="B">bicycle data</param>
        /// <param name="n">number of bicycles</param>
        /// <returns>Average price (0 if number of bicycles is 0) </returns>
        //static double Average(Bicycle[] B, int n)
        //{
        //    double sum = 0.0; double average = 0.0;
        //    for (int i = 0; i < n; i++)
        //    {
        //        sum += B[i].GetPrice();
        //    }
        //    // Check division by 0
        //    if (n == 0)
        //        average = 0.0;
        //    else
        //        average = sum / n;
        //    return average;
        //}

        /// <summary>
        /// Find and return which bicycle is the oldest
        /// </summary>
        /// <param name="B">bicycle data</param>
        /// <param name="n">number of bicycles</param>
        /// <returns>index of oldest bicycle</returns>
        //static int Oldest(Bicycle[] B, int n)
        //{
        //    int k = 0;
        //    for (int i = 0; i < n; i++)
        //        if (B[i].GetYear() < B[k].GetYear())
        //            k = i;
        //    return k;
        //}


        static void Read(string fv, Bicycle[] B, out int n, out string rentalPoint)
        {
            string bikeModel;
            int numOfBikes;
            int year;
            double price;
            using (StreamReader reader = new StreamReader(fv))
            {
                string line;
                line = reader.ReadLine();
                rentalPoint = line;
                string[] parts;
                line = reader.ReadLine();
                n = int.Parse(line);
                for (int i = 0; i < n; i++)
                {
                    line = reader.ReadLine();
                    parts = line.Split(';');
                    bikeModel = parts[0];
                    numOfBikes = int.Parse(parts[1]);
                    year = int.Parse(parts[2]);
                    price = double.Parse(parts[3]);
                    B[i] = new Bicycle(bikeModel, numOfBikes, year, price);
                }
            }
        }

        /// <summary>
        /// Prints bicycle data to textfile using table format
        /// </summary>
        /// <param name="file">Name of the result file</param>
        /// <param name="header">Label above table</param>
        /// <param name="rentalPoint">Name of bicycle rental point</param>
        /// <param name="B">Object collection to store bicycle data</param>
        /// <param name="n">number of bicycles</param>
    }
}
