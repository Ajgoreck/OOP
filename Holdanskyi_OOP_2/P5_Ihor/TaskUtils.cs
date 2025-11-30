using P5;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P5_Ihor
{
    /// <summary>
    /// Static class for handling calculations (4 tasks)
    /// </summary>
    static class TaskUtils
    {
        /// <summary>
        /// Task1: creates a doubly linked list of instructors (without repetitions)
        /// </summary>
        /// <param name="Modules">Doubly linked list of modules</param>
        /// <returns>Doubly linked list of instructors (derived data type: Instructor)
        /// (properties:
        /// surname of responsible instructor, name of responsible instructor</returns>
        public static GenericDoublyLinkedList<Instructor>
        CreateUniqueInstructorList(GenericDoublyLinkedList<Module> Modules)
        {
            GenericDoublyLinkedList<Instructor> Instructors =
            new GenericDoublyLinkedList<Instructor>();
            // Usage of implemented enumerator for navigation
            foreach (Module m in Modules)
            {
                string instructorName = m.InstructorName;
                string instructorSurName = m.InstructorSurname;
                Instructor instructor = new Instructor(instructorSurName,
                instructorName);
                // Avoid duplicates
                if (!Instructors.Contains(instructor))
                {
                    Instructors.AddToEnd(instructor);
                }
            }
            return Instructors;
        }

        /// <summary>
        /// Task2: inner mechanic
        /// Updates the number of students by module selection
        /// </summary>
        /// <param name="S">Doubly linked list of modules selected by students</param>
        /// <param name="M">Doubly linked list of modules</param>
        public static void UpdateStudentSelected(GenericDoublyLinkedList<SelectedModule> S,
        GenericDoublyLinkedList<Module> M)
        {
            foreach (Module m in M)
            {
                string nameOfModule = m.NameOfModule;
                int howMany = 0;
                foreach (SelectedModule sm in S)
                {
                    // Trim whitespace (from both sides)
                    if (sm.NameOfModule.Trim() ==
                     nameOfModule.Trim())
                    {
                        howMany++;
                    }
                }
                m.NumOfStudentsSelected = howMany;
            }
        }

        /// <summary>
        /// Task2: Remove instructors whose modules were not selected
        /// </summary>
        /// <param name="Instructors">Doubly linked list of instructors</param>
        /// <param name="Modules">Doubly linked list of modules</param>
        public static void RemoveNotSelected(GenericDoublyLinkedList<Instructor> Instructors,
        GenericDoublyLinkedList<Module> Modules)
        {
            foreach (Instructor instructor in Instructors)
            {
                int howMany = 0;
                foreach (Module m in Modules)
                {
                    // Trim whitespace (from both sides)
                    if (m.InstructorName.Trim() == instructor.InstructorName.Trim() &&
                     m.InstructorSurname.Trim() == instructor.InstructorSurname.Trim())
                    {
                        howMany = m.NumOfStudentsSelected;
                        break;
                    }
                }
                // Remove not selected
                if (howMany == 0)
                {
                    Instructors.Remove(instructor);
                }
            }
        }

        /// <summary>
        /// Task3: Finds the most popular instructor (last one)
        /// </summary>
        /// <param name="Modules"></param>
        /// <returns>All data (type: Instructor) of most popular instructor</returns>
        public static Instructor InstructorWithMostModules(GenericDoublyLinkedList<Module> Modules)
        {
            Instructor instructor = new Instructor();
            int moduleCount = 0;
            // Usage of custom enumerator (reverse)
            foreach (Module m in Modules.Reverse())
            {
                Instructor mI = new Instructor(m.InstructorSurname,
                m.InstructorName);
                int mc = 0;
                // Usage of custom enumerator (reverse)
                foreach (Module mv in Modules.Reverse())
                {
                    Instructor mvI = new Instructor(mv.InstructorSurname,
                    mv.InstructorName);
                    if (mvI.Equals(mI))
                        mc++;
                }
                // Search for last most popular instructor (if multiple exists)
                if (mc > moduleCount)
                {
                    moduleCount = mc;
                    instructor = mI;
                }
            }
            return instructor;
        }

        /// <summary>
        /// Task4: make a doubly linked list of modules for the specified instructor
        /// </summary>
        /// <param name="Modules">Doubly linked list of modules</param>
        /// <param name="I">Specified instructor (most popular) for search</param>
        /// <param name="found">Indicator if searched instructor is found</param>
        /// <returns>A doubly linked list of modules (type:string) for instructor</returns>
        public static GenericDoublyLinkedList<string> ModulesofInstructor
        (GenericDoublyLinkedList<Module> Modules, Instructor I, out bool found)
        {
            GenericDoublyLinkedList<string> DoublyLinkedListOfStrings = new
            GenericDoublyLinkedList<string>();
            found = false;
            foreach (Module m in Modules)
            {
                string module = m.NameOfModule;
                Instructor mI = new Instructor(m.InstructorSurname,
                m.InstructorName);
                // Select specified instructor
                if (mI.Equals(I))
                {
                    // Avoid duplicates
                    if (!DoublyLinkedListOfStrings.Contains(module))
                        DoublyLinkedListOfStrings.AddToEnd(module);
                    found = true;
                }
            }
            return DoublyLinkedListOfStrings;
        }

        /// <summary>
        /// Creates statistics counters for different operations.
        /// </summary>
        /// <param name="counter">The list of statistics counters.</param>
        public static void CreateStatistics(GenericDoublyLinkedList<Statistics> counter)
        {
            Statistics s1 = new Statistics("Students", 0);
            Statistics s3 = new Statistics("Modules", 0);
            Statistics s4 = new Statistics("Task1", 0);
            Statistics s5 = new Statistics("Task2", 0);
            Statistics s6 = new Statistics("Task3", 0);
            Statistics s7 = new Statistics("Task4", 0);


            counter.AddToEnd(s1);
            counter.AddToEnd(s3);
            counter.AddToEnd(s4);
            counter.AddToEnd(s5);
            counter.AddToEnd(s6);
            counter.AddToEnd(s7);
        }

        /// <summary>
        /// Updates the counter for a specific operation.
        /// </summary>
        /// <param name="counter">The list of statistics counters.</param>
        /// <param name="operation">The operation name.</param>
        public static void UpdateCounter(GenericDoublyLinkedList<Statistics> counter, string operation)
        {
            foreach (Statistics stat in counter)
            {
                if (stat.operation == operation)
                {
                    stat.count++;
                    break;
                }
            }
        }
    }
}
