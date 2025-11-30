using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PW3
{
    public class Pig : Animal, IEquatable<Animal>, IComparable<Animal>
    {
        
        public Pig() : base() 
        {
        }
        // Constructor with parameters: inherited from base class
        //public Pig(int id, string name, string breed, DateTime birthDate, Gender gender,
        //DateTime LastVaccination, bool aggresive) : base(id, name, breed, birthDate, gender)
        public Pig(int id, string name, string breed, DateTime birthDate, Gender gender)
            : base(id, name, breed, birthDate, gender)
        {
        }

        /// <summary>
        /// Constructor with parameters (calls polymorphic method)
        /// Inherited from base class
        /// </summary>
        /// <param name="data">Line to be fragmented</param>
        public Pig(string data) : base(data)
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
        }
        public override string ToString()
        {
            //return string.Format("{0, -10}{1, -10}{2, -10}{3, -10}{4, -10}{5, -10}", base.ToString());

            //return string.Format("|{0,5}| {1,-10} | {2,12} | {3,11} | {4, 11}| {5, 10}", GetType().Name,
            //    ID, Name,Breed, BirthDate.ToString("yyyy-MM-dd"), base.Gender,"|");
            return string.Format("|{0, 5}{1, -10}|", GetType().Name, base.ToString());
        }

        public override string ToCSVString()
        {
            return string.Format("|{0, 5}{1, -10}|", GetType().Name, base.ToCSVString());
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
        /// Overridden polymorphic method
        /// Required for filtering pigs of special care
        /// </summary>
        /// <returns>True if dog need specials care</returns>

        public override bool NeedSpecialCare()
        {
            if (base.Gender == Gender.Male)
            {
                if ((Age > 5) && (Age <= 9))
                    return true;
            }
            // Female
            else if (base.Gender == Gender.Female)
            {
                if ((Age > 5) && (Age <= 9))
                    return true;
            }
            return false;
        }
    }
}
