using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P1_ComplexGUI
{
    internal class ArrayofGrades
    {
        const int Cn = 50;
        private Grade[] Grades;
        private int count;

        public ArrayofGrades()
        {
            count = 0;
            Grades = new Grade[Cn];
        }
        public Grade GetGrade(int i) { return Grades[i]; }
        public int GetCount() { return count; }
        public void AddGrade(Grade st) { Grades[count++] = st; }
    }
}
