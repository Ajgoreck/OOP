using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PW3
{
    /// <summary>
    /// Static class for handling I/O file operations (reading, writing)
    /// </summary>
    static class IOUtils
    {
        public static Register Read(string fileName)
        {
            Register register = new Register();
            using (StreamReader reader = new StreamReader(fileName,
            Encoding.GetEncoding(1257)))
            {
                // Get header data and store it to register
                string animalDB = reader.ReadLine().Trim();
                register.DatabaseName = animalDB;
                string line = null;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] values = line.Split(';');
                    string type = values[0];
                    switch (type)
                    {
                        // Dog
                        case "D":
                            Dog dog = new Dog(line);
                            // Filter out duplicate data entries for dogs (calls Equals method)
                            if (!register.Contains(dog))
                                register.Add(dog);
                            break;
                        // Cat
                        case "C":
                            Cat cat = new Cat(line);
                            // Filter out duplicate data entries for cats (calls Equals method)
                            if (!register.Contains(cat))
                                register.Add(cat);
                            break;
                        //Pig
                        case "P":
                            Pig pig = new Pig(line);
                            if (!register.Contains(pig))
                                register.Add(pig);
                            break;
                        //unknown type
                        default:
                            break;
                    }
                }
            }
            return register;
        }
        public const string CCSV = @"SpecialCare.csv";
        public static void WriteToCSV(string file, bool supplyHeaders, Register register)
        {
            using (StreamWriter writer = new StreamWriter(file, false, Encoding.GetEncoding(1257)))
            {
                if (supplyHeaders)
                {
                    string headerFormat = string.Format("{0};",
                    register.DatabaseName);
                    writer.WriteLine(headerFormat);
                }
                string tableHeader = string.Format
                ("{0,5};{1, 6};{2,-10};{3,-12};{4,-8};{5,-8};{6};{7};",
                "Type",
               "ID",
               "Name",
               "Breed",
               "Birth Date",
                "Gender",
               "Vaccination",
               "Aggressive");
                writer.WriteLine(tableHeader);
                for (int i = 0; i < register.Count(); i++)
                {
                    Animal a = register.Get(i);
                    // usage of override method ToCSVString
                    writer.WriteLine(a.ToCSVString());
                }
            }
        }
    }
}
