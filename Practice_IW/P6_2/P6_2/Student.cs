using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P6_2
{
    internal class Student
    {
        private string name, // student name
        surname; // student surname
        private int course, // course
        spentTime; // time spent online
        private double average; // learning average
        /// <summary>
        /// Default constructor
        /// </summary>
        public Student()
        {
            name = "";
            surname = "";
            course = 0;
            spentTime = 0;
            average = 0.0;
        }
        /// <summary>
        /// Sets data to student
        /// </summary>
        /// <param name="name">new value of student name</param>
        /// <param name="surname">new value of student surname</param>
        /// <param name="course">new value of student course</param>
        /// <param name="average">new value of student learning average</param>
        public void Set(string name, string surname, int course, double average)
        {
            this.name = name;
            this.surname = surname;
            this.course = course;
            this.average = average;
        }
        /** sets online time */
        public void SetOnlineTIme(int time) { this.spentTime = time; }
        /** returns student name */
        public string GetName() { return name; }
        /** returns student surname */
        public string GetSurname() { return surname; }
        /** returns student course */
        public int GetCourse() { return course; }
        /** returns student learning average */
        public double GetLearningAverage() { return average; }
        /** returns student time spent onlie */
        public int GetOnlineTime() { return spentTime; }
        // Prints data about single student
        public override string ToString()
        {
            string line;
            line = string.Format("{0,-8} {1, -10} {2,2:d} {3, 10:f2}",
            surname, name, course, spentTime);
            return line;
        }
        /// <summary>
        /// Overloading operator for comparing 2 students
        /// </summary>
        /// <param name="first">First student (left side of operator)</param>
        /// <param name="second">Second student (right side of operator)</param>
        /// <returns>True if course of fist student is less than course of second student
        /// or is course is equal and online time of first student is less than online time
        /// of second student</returns>
        public static bool operator <= (Student first, Student second)
        {
            return first.course < second.course ||
            first.course == second.course && first.spentTime < second.spentTime;
        }
        /// <summary>
        /// Overloading operator for comparing 2 students
        /// </summary>
        /// <param name="first">First student (left side of operator)</param>
        /// <param name="second">Second student (right side of operator)</param>
        ///<returns>True if course of fist student is greater than course of second student
        /// or is course is equal and online time of first student is greater than online
        /// time of second student</returns>
        public static bool operator >=(Student first, Student second)
        {
            return first.course > second.course ||
            first.course == second.course && first.spentTime > second.spentTime;
        }
    }

}

