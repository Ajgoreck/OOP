using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P1_ComplexGUI
{
    internal class Student
    {
        // Auto-properties 
        public string NameS { get; set; }   // student name and surname 
        public Gender Gender { get; set; }   // student gender 
        public int Grade { get; set; }   // grade (evaluation) 

        /// <summary> 
        /// Constructor with parameters 
        /// </summary> 
        /// <param name="NameS">New value of student name, surname</param> 
        /// <param name="Grade">New value of student grade</param> 
        /// <param name="Gender">New value of student gender</param> 
        public Student(string NameS, int Grade, Gender Gender)
        {
            this.NameS = NameS;
            this.Gender = Gender;
            this.Grade = Grade;
        }

        /// <summary> 
        /// Print method for single student 
        /// </summary> 
        /// <returns>Concatenated string: surname, name, gender and grade   </returns> 
        public override string ToString()
        {
            string line;
            line = string.Format("{0, -17}  {1, -4}  {2, -6}", NameS, Grade, Gender);
            return line;
        }
    }
}
