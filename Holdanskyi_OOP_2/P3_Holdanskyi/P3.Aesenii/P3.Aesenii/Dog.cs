using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PW3
{
    public class Dog : Animal, IEquatable<Animal>, IComparable<Animal>
    {
        private const int VaccinationDuration = 1; // Dogs are vaccinated once a year
                                                   // Auto-properties
        public DateTime LastVaccination { get; set; } // Date of last vaccination for a dog
        public bool Aggresive { get; set; } // Indicator if dog is aggresive or not
                                            // Default constructor: inherited from base class
        public Dog() : base() { }
        // Constructor with parameters: inherited from base class
        public Dog(int id, string name, string breed, DateTime birthDate, Gender gender,
        DateTime LastVaccination, bool aggresive) : base(id, name, breed, birthDate, gender)
        {
            // Initialization of data fields, specific to Dog type
            this.LastVaccination = LastVaccination;
            this.Aggresive = aggresive;
        }

        /// <summary>
        /// Constructor with parameters (calls polymorphic method)
        /// Inherited from base class
        /// </summary>
        /// <param name="data">Line to be fragmented</param>
        public Dog(string data) : base(data)
        {
            SetData(data);
        }
        /// <summary>
        /// Extracts fragments from line and stores them to all properties of Dog class
        /// 5 properties are inherited from base class Animal
        /// </summary>
        /// <param name="line">Line to be fragmented</param>
        public override void SetData(string line)
        {
            base.SetData(line); // invoke routine from base class
            string[] values = line.Split(';');
            LastVaccination = DateTime.Parse(values[6]);
            Aggresive = bool.Parse(values[7]);
        }
        /// <summary>
        /// Method for creating a string output from class properties (data fields)
        /// 5 data fields are inherited from base class
        /// </summary>
        /// <returns>8 data fields: type of element (e.g. Dog), ID, Name, Breed, BirthDate, Gender,
        /// Aggressive, LastVaccinationDate concatenated to single string
        /// </returns>
        public override string ToString()
        {
            return string.Format("|{0,5} {1} | {2,12:yyyy-MM-dd} | {3,-9} |", GetType().Name,
            base.ToString(), this.LastVaccination, Aggresive);
        }
        /// <summary>
        /// Overridden polymorphic method (required for checking equality of 2 dogs)
        /// </summary>
        /// <param name="other">Other animals to be compared with</param>
        /// <returns>Inherited behavior from base class</returns>
        public override bool Equals(Animal other)
        {
            return base.Equals(other);
        }
        /// <summary>
        /// Overridden polymorphic method (required for built-in sort algorithm)
        /// </summary>
        /// <param name="other">Other animal to be compared to</param>
        /// <returns>
        /// 1 if aggressive is greater than aggressive of A
        /// or aggresive is equal to aggresive of A and name is less than name of A
        /// -1 if aggressive is less than aggressive of A
        /// or aggresive is equal to aggresive of A and name is greater than name of A
        /// 0 is returned otherwise
        /// </returns>
        public override int CompareTo(Animal other)
        {
            if (other is Dog)
            {
                Dog d = other as Dog;
                int cAggresive = this.Aggresive.CompareTo(d.Aggresive);
                int cName = String.Compare(base.Name, d.Name,
                StringComparison.CurrentCulture);
                if ((cAggresive < 0) || (cAggresive == 0 && (cName > 0)))
                    return 1;
                else if ((cAggresive > 0) || (cAggresive == 0 && (cName < 0)))
                    return -1;
                return 0;
            }
            else return -1; // when dog and not dog meet
        }
        /// <summary>
        /// Overridden polymorphic propery (get access modified)
        /// Calculates if dogs require vaccination or not
        /// </summary>
        public override bool RequiresVaccination
        {
            get
            {
                if (LastVaccination.Equals(DateTime.MinValue))
                {
                    return true;
                }
                return LastVaccination.AddYears(VaccinationDuration)
                .CompareTo(DateTime.Now) < 0;
            }
        }
        /// <summary>
        /// Overridden polymorphic method
        /// Required for filtering dogs of special care
        /// </summary>
        /// <returns>True if dog need specials care</returns>
        public override bool NeedSpecialCare()
        {
            int AgeLimitMale = 10;
            int AgeLimitFeMale = 12;
            // Evaluate not aggresive dogs
            if (Aggresive)
            {
                // Male
                if (base.Gender == Gender.Male)
                {
                    AgeLimitMale--;
                    if (Age > AgeLimitMale)
                        return true;
                }
                //Female
                else if (base.Gender == Gender.Female)
                {
                    AgeLimitFeMale--;
                    if (Age > AgeLimitFeMale)
                        return true;
                }
            }
            else
            {
                // Male
                if (base.Gender == Gender.Male)
                {
                    if (Age > AgeLimitMale)
                        return true;
                }
                //Female
                else if (base.Gender == Gender.Female)
                {
                    if (Age > AgeLimitFeMale)
                        return true;
                }
            }
            return false;
        }
        public override string ToCSVString()
        {
            return string.Format("{0,5};{1};{2,12:yyyy-MM-dd};{3,-9};", GetType().Name,
            base.ToCSVString(), this.LastVaccination, Aggresive);
        }
    }
}
