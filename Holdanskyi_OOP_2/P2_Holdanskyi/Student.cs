using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P2_Holdanskyi
{
    /// <summary>
    /// Class to store data for single student
    /// </summary>
    class Student
    {
        // Auto-Properties
        public string NameSurname { get; set; }
        public int L1 { get; set; }
        public int L2 { get; set; }
        public int L3 { get; set; }
        public int L4 { get; set; }
        /// <summary>
        /// Default constructor
        /// </summary>
        public Student() { }
        /// <summary>
        /// Copy constructor
        /// </summary>
        /// <param name="S">Data of student object to be copied from</param>
        public Student(Student S)
        {
            this.NameSurname = S.NameSurname;
            this.L1 = S.L1;
            this.L2 = S.L2;
            this.L3 = S.L3;
            this.L4 = S.L4;
        }
        /// <summary>
        /// Constructor with parameters
        /// </summary>
        /// <param name="NameSurname"> Student name and surname (string)</param>
        /// <param name="L1">Evaluation of L1 (int)</param>
        /// <param name="L2">Evaluation of L2 (int)</param>
        /// <param name="L3">Evaluation of L3 (int)</param>
        /// <param name="L4">Evaluation of L4 (int)</param>
        public Student(string NameSurname, int L1, int L2, int L3, int L4)
        {
            this.NameSurname = NameSurname;
            this.L1 = L1;
            this.L2 = L2;
            this.L3 = L3;
            this.L4 = L4;
        }
        // Overridden method Equals(), check object equality
        public override bool Equals(object myObject)
        {
            Student stud = myObject as Student;
            return stud.NameSurname == NameSurname;
        }
        // Overridden method GetHashCode()
        public override int GetHashCode()
        {
            return NameSurname.GetHashCode();
        }
        /// <summary>
        /// Calculates average of all lab works for single student
        /// </summary>
        /// <returns>Average value of L1, L2, L3 and L4</returns>
        public double StudentAverage()
        {
            return (double)(this.L1 + this.L2 + this.L3 + this.L4) / 4;
        }
        /// <summary>
        /// Student comparison method (comparer)
        /// </summary>
        /// <param name="other">Another student to be compared with</param>
        /// <returns> 1 if L1 evaluation is greater than evaluation of other L1
        /// -1 if L1 evaluation is less than evaluation of other L1
        /// 0 otherwise
        /// </returns>
        public int CompareTo(Student other)
        {
            if (this.L1 < other.L1)
                return 1;
            else if (this.L1 > other.L1)
                return -1;
            else if (this.L3 > other.L3)
                return 1;
            else if (this.L3 < other.L3)
                return -1;
            else
                return 0;
        }

        /// <summary>
        /// Method for creating a string output from class properties (data fields)
        /// </summary>
        /// <returns>NameSurname, L1, L2, L3, L4 properties with average value of all lab works
        /// concatenated to single string</returns>
        public override string ToString()
        {
            return string.Format("{0,-15} {1,5:d} {2,5:d} {3,5:d} {4,5:d} {5,8:f2}",
            NameSurname, L1, L2, L3, L4, StudentAverage());
        }
    }

}
