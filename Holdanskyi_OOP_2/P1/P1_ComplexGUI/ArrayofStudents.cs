using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P1_ComplexGUI
{
    internal class ArrayofStudents
    {
        const int Cn = 50;
        private Student[] Students; 
        private int count;
        
        public ArrayofStudents()
        {
            count = 0;
            Students = new Student[Cn];
        }
        public Student GetStudent(int i) { return Students[i]; }
        public int GetCount() { return count; }
        public void AddStudent(Student st) { Students[count++] = st; }
    }
}
