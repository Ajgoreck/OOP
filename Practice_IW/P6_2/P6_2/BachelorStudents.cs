using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P6_2
{
    internal class BachelorStudents
    {
        const int CMaxS = 1000; // max number of students
        const int CMaxD = 30; // max number of days
        private Student[] Students; // student data
        public int n { get; set; } // number of student
        private int[,] WWW; // time spent online
        public int m { get; set; } // number of days
        /// <summary>
        /// Default constructor (value initialization)
        /// </summary>
        public BachelorStudents()
        {
            n = 0;
            Students = new Student[CMaxS];
            m = 0;
            WWW = new int[CMaxS, CMaxD];
        }
        // Returns the i-th student from container
        public Student Get(int nr) { return Students[nr]; }
        // Adds a student to the end of array (Students)
        public void Add(Student ob) { Students[n++] = ob; }
        // Change data of i-th student to value of stud object
        public void ChangeStudent(int i, Student stud) { Students[i] = stud; }
        // Set the WWW matrix element, specified by row (i) and column (j) indexes to value r
        public void SetWWW(int i, int j, int r) { WWW[i, j] = r; }
        // Get the WWW matrix element, specified by row (i) and column (j) indexes
        public int GetWWW(int i, int j) { return WWW[i, j]; }
        // Swaps two lines in WWW matrix, specified by row numbers: nr1 and nr2
        public void SwapLinesWWW(int nr1, int nr2)
        {
            for (int j = 0; j < m; j++)
            {
                int d = WWW[nr1, j];
                WWW[nr1, j] = WWW[nr2, j];
                WWW[nr2, j] = d;
            }
        }
        /// <summary>
        /// Updates object container with actual values of
        /// online spent time from WWW matrix
        /// </summary>
        public void UpdateStudentData()
        {
            int sum;
            Student stud;
            for (int i = 0; i < n; i++)
            {
                sum = 0;
                for (int j = 0; j < m; j++)
                    sum = sum + WWW[i, j];
                stud = Get(i);
                stud.SetOnlineTIme(sum);
                ChangeStudent(i, stud);
            }
        }
        /// <summary>
        /// Sorts object container by course and online time
        /// REMARK: rows of WWW matrix are swapped also
        /// </summary>
        public void SortMinMax()
        {
            Student stud;
            for (int i = 0; i < n - 1; i++)
            {
                int minnr = i;
                for (int j = i + 1; j < n; j++)
                    if (Get(j) <= Get(minnr))
                        minnr = j;
                stud = Get(i);
                // Sorting affects Student object array and 2D array WWW of online spent times
                ChangeStudent(i, Get(minnr));
                ChangeStudent(minnr, stud);
                SwapLinesWWW(i, minnr);
            }
        }

    }
}
