using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace P6_2
{
    internal class Program
    {
        const string Cfd1 = "Students.txt";
        const string Cfd2 = "Time.txt";
        const string Cfr = "Results.txt";
        static void Main(string[] args)
        {
            BachelorStudents BS = new BachelorStudents();
            ReadStudents(Cfd1, ref BS);
            ReadTimes(Cfd2, ref BS);
            using (StreamWriter fr = new StreamWriter(Cfr, false))
            {
                fr.WriteLine(" Initial data");
                fr.WriteLine();
                fr.WriteLine("Number of students: {0}", BS.n);
                fr.WriteLine("Number of days: {0}", BS.m);
            }
            PrintStudents(Cfr, BS, " Bachelor students (online time = 0)");
            PrintTmes(Cfr, BS, "Student time spent online");
            using (StreamWriter fr = new StreamWriter(Cfr, true))
            {
                fr.WriteLine();
                fr.WriteLine(" Results");
            }
            BS.UpdateStudentData();
            PrintStudents(Cfr, BS, " Bachelor students (updated time != 0)");
            BS.SortMinMax();
            PrintStudents(Cfr, BS, " Bachelor students (sorted by course and online time)");
            PrintTmes(Cfr, BS, "Student time spent online (sorted)");

            using (StreamWriter fr = new StreamWriter(Cfr, true))
            {
                int C = 1; // First year students
                fr.WriteLine();
                if (AverageOnlineTimeForCourse(BS, C) != 0)
                    fr.WriteLine("{0} course students spent "
                    + "{1,6:f2} minutes online on average.",
                    C, AverageOnlineTimeForCourse(BS, C));
                else
                    fr.WriteLine("no students in course. {0}", C);
            }

            //5
            int studentsWithZeroOnlineTime = CountStudentsWithZeroOnlineTime(BS);
            using (StreamWriter fr = new StreamWriter(Cfr, true))
            {
                fr.WriteLine();
                fr.WriteLine($"Number of students with zero online time: {studentsWithZeroOnlineTime}");
                fr.WriteLine();
                fr.WriteLine(" Results");
            }
        }

        static int CountStudentsWithZeroOnlineTime(BachelorStudents BS)
        {
            int count = 0;

            for (int i = 0; i < BS.n; i++)
            {
                bool spentAnyTimeOnline = false;

                for (int j = 0; j < BS.m; j++)
                {
                    if (BS.GetWWW(i, j) > 0)
                    {
                        spentAnyTimeOnline = true;
                        break;
                    }
                }

                if (!spentAnyTimeOnline)
                {
                    count++;
                }
            }

            return count;
        }


        static double AverageOnlineTimeForCourse(BachelorStudents BS, int C)
        {
            double sum = 0;
            int count = 0;
            for (int i = 0; i < BS.n; i++)
                if (BS.Get(i).GetCourse() == C)
                {
                    count++;
                    sum = sum + BS.Get(i).GetOnlineTime();
                }
            if (count != 0)
                return sum / count;
            else
                return 0;
        }

        /// <summary>
        /// Read initial data from first file to complex container
        /// </summary>
        /// <param name="fd">Initial data text name of first file</param>
        /// <param name="BS">Data of complex container</param>
        static void ReadStudents(string fd, ref BachelorStudents BS)
        {
            string surname, name;
            int course, nn;
            double average;
            string line;
            using (StreamReader reader = new StreamReader(fd))
            {
                line = reader.ReadLine();
                string[] parts;
                nn = int.Parse(line);
                for (int i = 0; i < nn; i++)
                {
                    line = reader.ReadLine();
                    parts = line.Split(';');
                    surname = parts[0];
                    name = parts[1];
                    course = int.Parse(parts[2]);
                    average = double.Parse(parts[3]);
                    Student stud;
                    stud = new Student();
                    stud.Set(surname, name, course, average);
                    BS.Add(stud);
                }
            }
        }

        static void ReadTimes(string fd, ref BachelorStudents BS)
        {
            int time, nn, mm;
            string line;
            using (StreamReader reader = new StreamReader(fd))
            {
                line = reader.ReadLine();
                string[] parts;
                nn = int.Parse(line);
                line = reader.ReadLine();
                mm = int.Parse(line);
                BS.m = mm;
                for (int i = 0; i < BS.n; i++)
                {
                    line = reader.ReadLine();
                    parts = line.Split(' ');
                    for (int j = 0; j < BS.m; j++)
                    {
                        time = int.Parse(parts[j]);
                        BS.SetWWW(i, j, time);
                    }
                }
            }
        }
        /// <summary>
        /// Prints student data from complex container
        /// to a separate file
        /// </summary>
        /// <param name="fv">Result file name</param>
        /// <param name="BS">Data of complex container</param>
        /// <param name="header">Label (note) above table</param>
        static void PrintStudents(string fv, BachelorStudents BS, string header)
        {
            using (StreamWriter fr = new StreamWriter(Cfr, true))
            {
                string line = new string('-', 46);
                fr.WriteLine(header);
                fr.WriteLine();
                fr.WriteLine(line);
                fr.WriteLine(" No. Name Surname Course Online time (min.) ");
                fr.WriteLine(line);
                for (int i = 0; i < BS.n; i++)
                    fr.WriteLine(" {0}. {1} ", i + 1, BS.Get(i).ToString());
                fr.WriteLine(line);
                fr.WriteLine();
            }
        }
        static void PrintTmes(string fv, BachelorStudents BS, string comment)
        {
            using (StreamWriter fr = new StreamWriter(Cfr, true))
            {
                fr.WriteLine("{0} in {1} days.", comment, BS.m);
                fr.WriteLine();
                for (int i = 0; i < BS.n; i++)
                {
                    fr.Write("{0,4:d}. ", i + 1);
                    for (int j = 0; j < BS.m; j++)
                        fr.Write("{0,3:d} ", BS.GetWWW(i, j));
                    fr.WriteLine();
                }
            }
        }

    }
}
