using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PW3
{
    public class Register
    {
        public string DatabaseName { get; set; } // Header data
        private List<Animal> Animals; // Animal data (dynamic array)
                                      // Default constructor
        public Register()
        {
            DatabaseName = "";
            Animals = new List<Animal>();
        }
        /// <summary>
        /// Creates a copy of animal register data (copy constructor)
        /// </summary>
        /// <param name="register">Register object from which data is copied</param>
        public Register(Register register)
        {
            Animals = new List<Animal>();
            for (int i = 0; i < register.Count(); i++)
            {
                Animal a = register.Get(i);
                this.Animals.Add(a);
            }
        }
        //--------------Interface methods--------------------------------------------
        public int Count() { return this.Animals.Count(); }
        public void Add(Animal animal) { this.Animals.Add(animal); }
        public Animal Get(int i) { return this.Animals[i]; }
        public void Put(int i, Animal animal) { this.Animals[i] = animal; }
        public bool Contains(Animal animal) { return Animals.Contains(animal); }
        /// <summary>
        /// Wrapper method: uses Sort from C# List (considers comparison method CompareTo()
        /// </summary>
        //public void Sort()
        //{
        //    this.Animals.Sort();
        //}
        public void Sort()
        {
            int maxInd; // index of element with maximum value
            for (int i = 0; i < Count() - 1; i++)
            {
                maxInd = i;
                for (int j = i + 1; j < Count(); j++)
                {
                    if (Get(j).CompareTo(Get(maxInd)) < 0)
                        maxInd = j;
                }
                Animal temp = Get(i);
                Put(i, Get(maxInd));
                Put(maxInd, temp);
            }
        }
        //int maxInd; // index of element with maximum value
        //for (int i = 0; i < Count() - 1; i++)
        //{
        //    maxInd = i;
        //    for (int j = i + 1; j < Count(); j++)
        //    {
        //        if (Get(j).CompareTo(Get(maxInd)) > 0)
        //            maxInd = j;
        //    }
        //    Animal temp = Get(i);
        //    Put(i, Get(maxInd));
        //    Put(maxInd, temp);
        //}
        public void AddRange(Register ToBeAdded)
        {
            this.Animals.AddRange(ToBeAdded.Animals); // Call C# List method AddRange
        }
        // Task1: Finds and returns two oldest animals
        public bool TwoOldestAnimals(out Animal Oldest1, out Animal Oldest2)
        {
            Oldest1 = Get(0);
            Oldest1.Age = -1;
            Oldest2 = Get(0);
            Oldest2.Age = -1;
            if (Count() < 2) return false;
            //--- Value initialization -----------------------
            if (Get(0).Age > Get(1).Age)
            {
                Oldest1 = Get(0); Oldest2 = Get(1);
            }
            else
            {
                Oldest1 = Get(1); Oldest2 = Get(0);
            }
            //---Search---------------
            for (int i = 2; i < Count(); i++)
            {
                if (Get(i).Age > Oldest1.Age)
                {
                    Oldest2 = Oldest1;
                    Oldest1 = Get(i);
                }
                else if (Get(i).Age > Oldest2.Age)
                    Oldest2 = Get(i);
            }
            return true;
        }
        //Task2: Finds animals that require vaccination
        public Register RequireVaccination()
        {
            Register RVaccination = new Register();
            for (int i = 0; i < Count(); i++)
            {
                Animal animal = Get(i);
                if (animal.RequiresVaccination) // use of polymorphic property
                {
                    RVaccination.Add(animal);
                }
            }
            return RVaccination;
        }

        //Task3: finds the number of aggressive dogs in animal register
        public int CountAggresiveDogs()
        {
            int howMany = 0;
            for (int i = 0; i < Count(); i++)
            {
                Animal a = Get(i);
                // Check for animal type: Dog
                if (a is Dog && (a as Dog).Aggresive)
                    howMany++;
            }
            return howMany;
        }

        //Task4: finds animal of specified type that need special care
        public void NeedSpecialCareOfType(Type AType, ref Register sRegister)
        {
            for (int i = 0; i < Count(); i++)
            {
                Animal animal = Get(i);
                if (AType.IsInstanceOfType(animal))
                {
                    if (animal.NeedSpecialCare())
                        sRegister.Add(animal);
                }
            }
        }
    }
}
