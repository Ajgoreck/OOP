using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace P4IW
{
    internal class Student
    {
        private string name, surname, group;
        private int numberofgrades, averageGrade;
        private Grades grades;

        private int numberStudents;

        public Student()
        {
            name = "";
            surname = "";
            group = "";
            numberofgrades = 0;
            grades = new Grades();
            averageGrade = 0;

            numberStudents = 0;

        }
        public void AddGrade(int grade)
        {
            this.grades.Add(grade);
        }
        public int GradeCount()
        {
            return grades.Get();
        }
        public int GetGrade(int index)
        { return grades.Get(index); }
        public string GetSurname() { return surname; }
        public string GetName() { return name; }
        public string GetGroup() { return group; }


        public void AddStudentNumber()
        {
            numberStudents++;

        }

        public void SetSurname(string surname) { this.surname = surname; }
        public void SetName(string name) { this.name = name; }
        public void SetGroup(string group) { this.group = group; }

        public void Set(string surname, string name, string group, int numberofgrades)
        {
            this.surname = surname;
            this.name = name;
            this.group = group;
            this.numberofgrades = numberofgrades;
        }
        public override string ToString()
        {
            string line;
            line = string.Format("{0, -12} {1, -9} {2, -10} {3, 2} {4, 18}        ", surname, name, group, numberofgrades, Average(grades));
            for (int i = 0; i < grades.Get(); i++)
                line = line + string.Format("{0, 3:d}", grades.Get(i));
            return line;
        }
        public int Average(Grades grades)
        {
            double total = 0;
            int average;
            for (int i = 0; i < grades.Get(); i++)
            {
                total += grades.Get(i);
            }
            average = (int)Math.Round(total / grades.Get());
            return average;
        }
        public static bool operator <=(Student student1, Student student2)
        {
            int h = String.Compare(student1.group, student2.group, StringComparison.CurrentCulture);
            if ((student1.averageGrade > student2.averageGrade) || (student1.averageGrade == student2.averageGrade)
                && (h > 0)) return true;
            else return false;
        }
        public static bool operator >=(Student student1, Student student2)
        {
            int h = String.Compare(student1.group, student2.group, StringComparison.CurrentCulture);
            if ((student1.averageGrade > student2.averageGrade) || (student1.averageGrade == student2.averageGrade)
                   && (h > 0)) return true;
            else return false;
        }
        public override bool Equals(object obj)
        {
            Student stud = obj as Student;
            return stud.name == name;
        }
        public override int GetHashCode()
        {
            return name.GetHashCode();
        }
    }
}
