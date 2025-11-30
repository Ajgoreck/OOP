using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PW3
{
    public class Cat : Animal, IEquatable<Animal>, IComparable<Animal>
    {
        private const int VaccinationDurationMonths = 6; // Cats are vaccinated twice a year
                                                         // Auto-properties
        public DateTime LastVaccination { get; set; } // Date of last vaccination for a cat

        // Default constructor
        public Cat() : base() { }
        // Constructor with parameters: inherited from base class
        public Cat(int id, string name, string breed, DateTime birthDate, Gender gender,
       DateTime LastVaccination) : base(id, name, breed, birthDate, gender)
        {
            // Initialization of data fields, specific to Cat type
            this.LastVaccination = LastVaccination;
        }
        /// <summary>
        /// Constructor with parameters (calls polymorphic method)
        /// Inherited from base class
        /// </summary>
        /// <param name="data">Line to be fragmented</param>
        public Cat(string data) : base(data)
        {
            SetData(data);
        }
        /// <summary>
        /// Extracts fragments from line and stores them to all properties of Cat class
        /// 5 properties ar inheritec from base class Animal
        /// </summary>
        /// <param name="line">Line to be fragmented</param>
        public override void SetData(string line)
        {
            base.SetData(line);
            string[] values = line.Split(';');
            LastVaccination = DateTime.Parse(values[6]);
        }
        /// <summary>
        /// Method for creating a string output from class properties (data fields)
        /// 5 data fields are inherited from base class
        /// </summary>
        /// <returns>7 data fields: type of element (e.g. Cat), ID, Name, Breed, BirthDate, Gender,
        /// LastVaccinationDate concatenated to single string
        /// </returns>
        public override string ToString()
        {
            return string.Format("|{0,5} {1,-10} | {2,12:yyyy-MM-dd} | {3,11}", GetType().Name,
            base.ToString(), this.LastVaccination, "|");
        }
        /// <summary>
        /// Overridden polymorphic method (required for checking equality of 2 cats)
        /// </summary>
        /// <param name="other">Other animals to be compared with</param>
        /// <returns>Inherited behaviour from base class</returns>
        public override bool Equals(Animal other)
        {
            return base.Equals(other);
        }
        /// <summary>
        /// Overridden polymorphic method (required for built-in sort algorithm)
        /// </summary>
        /// <param name="other">Other animal to be compared to</param>
        /// <returns>
        /// 1 if vaccination date is less than vaccination date of A
        /// or vaccination date is equal to vaccination date of A and name is greater than name of A
        /// -1 if vaccination date is greater than vaccination date of A
        /// or vaccination date is equal to vaccination date of A and name is less than than name of A
        /// 0 is returned otherwise
        /// </returns>
        public override int CompareTo(Animal other)
        {
            if (other is Cat)
            {
                Cat c = other as Cat;
                int cName = String.Compare(base.Name, c.Name,
                StringComparison.CurrentCulture);
                int cDate = this.LastVaccination.CompareTo(c.LastVaccination);
                if ((cDate < 0) || (cDate == 0 && (cName > 0)))
                    return 1;
                else if ((cDate > 0) || (cDate == 0 && (cName < 0)))
                    return -1;
                return 0;
            }
            else return -1; // when cat and not cat meet
        }
        /// <summary>
        /// Overridden polymorphic property (get access modified)
        /// Calculates if cats require vaccination or not
        /// </summary>
        public override bool RequiresVaccination
        {
            get
            {
                if (this.LastVaccination.Equals(DateTime.MinValue))
                {
                    return true;
                }
                return LastVaccination.AddMonths(VaccinationDurationMonths)
                .CompareTo(DateTime.Now) < 0;
            }
        }
        /// <summary>
        /// Overridden polymorphic method
        /// Required for filtering cats of special care
        /// </summary>
        /// <returns>True if cat need specials care</returns>
        public override bool NeedSpecialCare()
        {
            // Male
            if (base.Gender == Gender.Male)
            {
                if ((Age > 11) && (Age <= 14))
                    return true;
            }
            // Female
            else if (base.Gender == Gender.Female)
            {
                if ((Age >= 10) && (Age <= 15))
                    return true;
            }
            return false;
        }
        public override string ToCSVString()
        {
            return string.Format("{0,5};{1,-10};{2,12:yyyy-MM-dd};{3,11}", GetType().Name,
            base.ToCSVString(), this.LastVaccination, ";");
        }
    }
}
