using P4IW;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P4.Container
{
    internal class Program
    {
        const string initial = "Students.txt";
        const string results = "Results.txt";
        static void Main(string[] args)
        {
            if (File.Exists(results))
                File.Delete(results);
            string facultyName;
            Faculty faculty = new Faculty();
            Read(initial, ref faculty, out facultyName);
            Print(facultyName, results, faculty);
            faculty.Sort();
            Print("Sorted", results, faculty);
            Faculty facultypopular = new Faculty();
            string mostp = faculty.FindMostPopularGroups();
            Console.WriteLine(mostp);
        }
        static void Read(string filename, ref Faculty FacultySt, out string facultyName)
        {
            using (StreamReader reader = new StreamReader(filename))
            {
                facultyName = reader.ReadLine();
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split(';');
                    string name = parts[0];
                    string surname = parts[1];
                    string group = parts[2];
                    int numberOfGrades = int.Parse(parts[3]);
                    string[] grades = parts[4].Trim().Split(new[] { ' ' },
                        StringSplitOptions.RemoveEmptyEntries);
                    Student student = new Student();
                    student.Set(name, surname, group, numberOfGrades);
                    foreach (string g in grades)
                    {
                        int grade = int.Parse(g);
                        student.AddGrade(grade);
                    }
                    FacultySt.Add(student);
                }
            }
        }
        static void Print(string header, string file, Faculty faculty)
        {
            string top =
                "---------------------------------------------------------------------------\r\n"
               + "Name         Surname      Group   No. of Grades  Average grade  Grades\r\n"
               + "--------------------------------------------------------------------------";
            using (StreamWriter writer = new StreamWriter(file, true))
            {
                writer.WriteLine(header);
                writer.WriteLine(top);
                for (int i = 0; i < faculty.Get(); i++)
                {
                    writer.WriteLine("{0}", faculty.Get(i).ToString());
                }
                writer.WriteLine("--------------------------------------------------------------------------");
            }
        }
    }
}