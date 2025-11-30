/*
 * P175B123 CW1 example task (project)
 */
using System;
using System.Data;
using System.Data.SqlTypes;
using System.IO;
using System.Runtime.InteropServices;

namespace CW1_ExampleTask_PRJ
{
    class City
    {
        // Auto-properties  
        public string CityName { get; set; }
        public string CountryName { get; set; }
        public int Population { get; set; }             // thousands    
        public int Area { get; set; }                   // km2
        public DateTime Establishment { get; set; }

        // Default constructor
        public City()
        {

        }

        // Constructor with parameters
        public City(string CityName, string CountryName, int Population, int Area, DateTime Establishment)
        {
            this.CityName = CityName;
            this.CountryName = CountryName;
            this.Population = Population;
            this.Area = Area;
            this.Establishment = Establishment;
        }

        // TODO (0.2): Implement copy constructor
        public City(City C)
        {
            this.CityName = C.CityName;
            this.CountryName = C.CountryName;
            this.Population = C.Population;
            this.Area = C.Area;
            this.Establishment = C.Establishment;
        }

        // TODO (0.3): override Equals method by given header
        // Check city name for equality
        public override bool Equals(object myObject)
        {
            City city = myObject as City;
            return city.CityName == CityName;
            // TODO: implement method return value and comment given line (exception)
            //throw new NotImplementedException();
        }

        // TODO (0.2): override GetHashCode method by given header
        public override int GetHashCode()
        {
            return CityName.GetHashCode();
            // TODO: implement method return value and comment given line (exception)
            //throw new NotImplementedException();
        }

        // TODO (0.4): implement CompareTo method
        // Compare citizen population and name of city
        public int CompareTo(City other)
        {
            if (this.Population > other.Population) return 1;
            else if (this.Population == other.Population && this.CityName.CompareTo(other.CityName) < 0) return 1;
            else return -1;
            // TODO: implement method return value and comment given line (exception)
            //throw new NotImplementedException();
        }

        // TODO (0.4): override ToString method
        // Display all properties as a formatted string
        public override string ToString()
        {
            string line;
            line = string.Format("{0, -12} {1, -15}  {2,-5:d} {3,-5:d} {4,-20: yyyy-mm-dd}", CityName, CountryName, Population, Area, Establishment);
            return line;
            // TODO: implement method return value and comment given line (exception)
            //throw new NotImplementedException();
        }
    }
    /// <summary>
    /// 1D container class with dynamic memory allocation
    /// </summary>
    class ArrayOfCity
    {
        private City[] Cities;                      // City data (array)
        public int Count { get; private set; }      // Container size   
        private int Capacity;                       // Container capacity

        // TODO (0.3): implement constructor (default capacity is 16)
        public ArrayOfCity(int capacity = 16)
        {
            this.Capacity = capacity;
            this.Cities = new City[Capacity];
        }
        // TODO (0.5): implement method by given header
        /// <summary>
        /// Copies container elements (from left to right) if minimumCapacity > Capacity
        /// </summary>
        /// <param name="minimumCapacity">Minimum capacity of container</param>
        private void EnsureCapacity(int minimumCapacity)
        {
            if (minimumCapacity > this.Capacity)
            {
                City[] temp = new City[minimumCapacity];
                for (int i = 0; i < this.Count; i++)
                {
                    temp[i] = this.Cities[i];
                }
                this.Capacity = minimumCapacity;
                this.Cities = temp;
            }

        }

        // TODO (0.3): implement method by given header
        // Adds city element to the end of container
        public void Add(City city)
        {
            if (this.Count == this.Capacity)
            {
                this.EnsureCapacity(this.Capacity * 2);
            }
            this.Cities[this.Count++] = city;
        }

        // TODO (0.2): implement method by given header
        // Retrieves element by index from container
        public City Get(int index)
        {
            return this.Cities[index];
            // TODO: implement method return value and comment given line (exception)
            //throw new NotImplementedException();
        }


        // TODO (0.7): implement method by given header 
        // Removes single element by value from container
        // Call Equals method
        public void Remove(City city)
        {
            for (int i = 0; i < this.Count; i++)
            {
                if (city.Equals(this.Cities[i]))
                {
                    for (int j = i; j < this.Count - 1; j++)
                    {
                        Cities[j] = Cities[j + 1];
                    }
                    this.Count--;
                    this.Cities[Count] = null;
                    break;
                }
            }
        }

        // TODO (1.5): implement method by given header 
        // Call CompareTo method
        // Use bubble sort algorithm
        public void Sort()
        {
            bool flag = true;
            while (flag)
            {
                for(int i=0; i<this.Count-1; i++)
                {
                    City a = this.Cities[i];
                    City b = this.Cities[i+1];
                    if (a.CompareTo(b) < 0)
                    {
                        flag = false;
                        this.Cities[i] = b;
                        this.Cities[i + 1] = a;
                    }
                }
            }
            
        }

    }

    class Program
    {
        const string CFd = "Data.txt";
        static void Main(string[] args)
        {
            if (File.Exists("Results.txt")) { File.Delete("Results.txt"); }
            // TODO (1.5): Add required commands
            // Create container object M and read initial data to it
            ArrayOfCity M = new ArrayOfCity();
            Read("Data.txt", M);
            // Print contents of M
            Print("Initial data M", M);
            // Enter establishment year (filter) from keyboard
            Console.WriteLine("Enter establishment year");
            int year = int.Parse(Console.ReadLine());
            // Create container V
            ArrayOfCity V = new ArrayOfCity();
            Create(M, ref V, year);
            // Execute operations in container V as indicated in task
            V.Sort();
            Print("V", V);
            Console.WriteLine("Enter name of country");
            string country = Console.ReadLine();
            Console.WriteLine();
            City city = LargestArea(V, country);
            Console.WriteLine(city);
        }


        // Reads initial data from file filename to container Cities
        // Cities - container of city data
        // filename - initial data file name
        static void Read(string filename, ArrayOfCity Cities)
        {
            using (StreamReader reader = new StreamReader(filename))
            {
                string line = null;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split(';');
                    string city = parts[0];
                    string country = parts[1];
                    int population = Convert.ToInt32(parts[2]);
                    int area = Convert.ToInt32(parts[3]);
                    DateTime eDate = DateTime.Parse(parts[4]);
                    City c = new City(city, country, population, area, eDate);
                    Cities.Add(c);
                }
            }
        }

        // TODO (1): implement method by given header
        // Prints contnents of container Cities elements using table format 
        // Cities - container of city data
        // header - note (label) above table
        static void Print(string header, ArrayOfCity Cities)
        {
            const string top = "-----------------------------------\n" +
                                "City  Country  Population  Area  Establishment\n" +
                                "-----------------------------------";
            using (StreamWriter fr = new StreamWriter("Results.txt", true))
            {
                fr.WriteLine("\n    " + header);
                fr.WriteLine(top);
                for (int i = 0; i < Cities.Count; i++)
                {
                    City temp = Cities.Get(i);
                    fr.WriteLine(temp.ToString());
                }
            }
        }

        // TODO (1): implement method by given header
        // Creates a container of cities (deep copy, call copy constructor) of specified establishment year y
        // Cities - container of city data
        // Filtered - result container of cities of specified establishment year
        // y - specified establishment year (filter)
        static void Create(ArrayOfCity Cities, ref ArrayOfCity Filtered, int y)
        {
            for (int i = 0; i < Cities.Count; i++)
            {
                if (Cities.Get(i).Establishment.Year == y)
                {
                    City temp = new City(Cities.Get(i).CityName, Cities.Get(i).CountryName, Cities.Get(i).Population, Cities.Get(i).Area, Cities.Get(i).Establishment);
                    Filtered.Add(temp);
                }
            }
        }

        // TODO (1.5): implement method by given header
        // Finds city which occupies the largest area of specified country c
        // Cities - container of city data
        // c - specified country (filter)
        static City LargestArea(ArrayOfCity Cities, string c)
        {
            int max = 0;
            City temp = new City();
            for (int i=0; i<Cities.Count; i++)
            {
                if(Cities.Get(i).Area > max)
                {
                    max= Cities.Get(i).Area;
                    temp = Cities.Get(i);
                }
            }
            return temp;
            // TODO: implement method return value and comment given line (exception)
            //throw new NotImplementedException();
        }

    }
}
