using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P2_Holdanskyi
{
    /// <summary>
    /// Container class to store array of students
    /// Size of the container is changed dynamically.
    /// </summary>
    class ArrayOfStudents
    {
        private Student[] Students; // Student data (array)
        public int Count { get; private set; } // Container size
        private int Capacity; // Container capacity
        /// <summary>
        /// Constructor (default capacity is 16)
        /// </summary>
        /// <param name="capacity"></param>
        public ArrayOfStudents(int capacity = 16)
        {
            this.Capacity = capacity;
            this.Students = new Student[capacity];
        }
        /// <summary>
        /// Creates a copy of student data (copy constructor)
        /// </summary>
        /// <param name="copy">Object from which data is copied</param>
        public ArrayOfStudents(ArrayOfStudents copy) : this(copy.Count) //call another constructor
        {
            for (int i = 0; i < copy.Count; i++)
            {
                Student s = copy.Get(i);
                this.Add(new Student(s)); // Calls copy constructor of Student
                                          // !!! Alternative approach is commented below
                                          // this.Add(new Student(s.NameSurname, s.L1, s.L2, s.L3, s.L4));
            }
        }
        /// <summary>
        /// Copies container elements (from left to right) if minimumCapacity > Capacity
        /// </summary>
        /// <param name="minimumCapacity">Minimum capacity of container</param>
        private void EnsureCapacity(int minimumCapacity)
        {
            if (minimumCapacity > this.Capacity)
            {
                Student[] temp = new Student[minimumCapacity];
                for (int i = 0; i < this.Count; i++)
                {
                    temp[i] = this.Students[i];
                }
                this.Capacity = minimumCapacity;
                this.Students = temp;
            }
        }
        /// <summary>
        /// Add element to the end of container
        /// </summary>
        /// <param name="student">Element to be added</param>
        public void Add(Student student)
        {
            if (this.Count == this.Capacity) //container is full
            {
                EnsureCapacity(this.Capacity * 2);
            }
            this.Students[this.Count++] = student;
        }
        /// <summary>
        /// Gets element from container by index
        /// </summary>
        /// <param name="index">Element location (position) in container</param>
        /// <returns>Student object</returns>
        public Student Get(int index)
        {
            return this.Students[index];
        }
        /// <summary>
        /// Search for element student in container
        /// </summary>
        /// <param name="student">Element that is searched</param>
        /// <returns>True if student is found in container (false otherwise)</returns>
        public bool Contains(Student student)
        {
            for (int i = 0; i < this.Count; i++)
            {
                if (this.Students[i].Equals(student))
                {
                    return true;
                }
            }
            return false;
        }
        /// <summary>
        /// Bubble sort method
        /// </summary>
        public void Sort()
        {
            bool flag = true;
            while (flag)
            {
                flag = false;
                for (int i = 0; i < this.Count - 1; i++)
                {
                    Student a = this.Students[i];
                    Student b = this.Students[i + 1];
                    if (a.CompareTo(b) < 0)
                    {
                        this.Students[i] = b;
                        this.Students[i + 1] = a;
                        flag = true;
                    }
                } // for
            } // while
        } // Sort method
    }
}
