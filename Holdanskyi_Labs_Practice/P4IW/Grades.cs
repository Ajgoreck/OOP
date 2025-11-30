using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P4IW
{
    internal class Grades
    {
        const int Max = 100;
        private int[] ArrayOfGrades;
        private int n;
        public Grades()
        {
            n = 0;
            ArrayOfGrades = new int[Max];
        }
        public int Get() { return n; }
        public int Get(int i) { return ArrayOfGrades[i]; }
        public void Add(int grade) { if (n < Max) ArrayOfGrades[n++] = grade; }
    }
}

