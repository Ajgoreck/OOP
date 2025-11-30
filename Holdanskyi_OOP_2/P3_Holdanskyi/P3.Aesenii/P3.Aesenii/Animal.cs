using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PW3
{
    public abstract class Animal : IEquatable<Animal>, IComparable<Animal>
    {
        // Auto-properties
        public int ID { get; set; } // Animal identifier (int)
        public string Name { get; set; } // Name of animal (string)
        public string Breed { get; set; } // Breed of animal (string)
        public DateTime BirthDate { get; set; } // Birthdate of animal (DateTime)
        public Gender Gender { get; set; } // Gender of animal (male or female)
                                           // Default constructor
        //public abstract bool RequiresVaccination { get; }
        public virtual bool RequiresVaccination
        {
            get { return false; }
        }
        public abstract bool NeedSpecialCare();


        public Animal() { }
        // Constructor with parameters
        public Animal(int id, string name, string breed, DateTime birthDate, Gender gender)
        {
            this.ID = id;
            this.Name = name;
            this.Breed = breed;
            this.BirthDate = birthDate;
            this.Gender = gender;
        }
        /// <summary>
        /// Constructor with parameters (calls polymorphic method)
        /// </summary>
        /// <param name="data">Line to be fragmented</param>
        public Animal(string data)
        {
            SetData(data);
        }
        /// <summary>
        /// Extracts fragments from line and stores them to all 5 class properties
        /// Polymorphic virtual method i.e. may be overriden in derived (child) classes
        /// </summary>
        /// <param name="line">Line to be fragmented</param>
        public virtual void SetData(string line)
        {
            string[] values = line.Split(';');
            ID = int.Parse(values[1]);
            Name = values[2];
            Breed = values[3];
            BirthDate = DateTime.Parse(values[4]);
            Gender g;
            Enum.TryParse(values[5], out g); //tries to convert value to enum
            Gender = g;
        }
        /// <summary>
        /// Method for creating a string output from class properties (data fields)
        /// Inherited from Object class
        /// </summary>
        /// <returns>ID, Name, Breed, BirthDate and Gender concatenated to single string</returns>
        public override string ToString()
        {
            return String.Format("| {0,8} | {1,-10} | {2,-12} | {3,-12:yyyy-MM-dd} | {4,-8}",
            ID,
            Name,
            Breed,
           BirthDate,
           Gender);
        }
        // private variable (referenced in property Age)
        private int age;
        /// <summary>
        /// Property: age of animal
        /// </summary>
        public int Age
        {
            // Mechanism to retrieve (get) value of age
            get
            {
                DateTime today = DateTime.Today;
                age = today.Year - this.BirthDate.Year;
                if (this.BirthDate.Date > today.AddYears(-age))
                {
                    age--;
                }
                return age;
            }
            set
            {
                // Mechanism to store value of age if set outside of class
                age = value;
            }
        }
        /// <summary>
        /// Default comparer: by breed and gender of animal
        /// Polymorphic virtual method i.e. may be overriden in derived (child) classes
        /// </summary>
        /// <param name="other">Another animal object to be compared</param>
        /// <returns>1 if Breed is greater than other Breed
        /// 0 if Breed is equal to other brred and Gender is greater than other gender
        /// </returns>
        public virtual int CompareTo(Animal other)
        {
            int result = this.Breed.CompareTo(other.Breed);
            if (result == 0)
            {
                return this.Gender.CompareTo(other.Gender);
            }
            return result;
        }
        /// <summary>
        /// Equality check method for two animals
        /// Polymorphic method: can be overridden in derived (child) classes
        /// </summary>
        /// <param name="other">Other animal to be mathced with</param>
        /// <returns>True if ID of one animal match ID of other animal</returns>
        public virtual bool Equals(Animal other)
        {
            return this.ID == other.ID;
        }
        public virtual string ToCSVString()
        {
            return String.Format("{0,8};{1,-10};{2,-12};{3,-12:yyyy-MM-dd};{4,-8}",
            ID,
            Name,
            Breed,
            BirthDate,
            Gender);
        }
    }
}
