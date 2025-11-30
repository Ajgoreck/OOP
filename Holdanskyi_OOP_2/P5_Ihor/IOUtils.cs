using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P5_Ihor
{
    /// <summary>
    /// Static class for handling I/O file operations (reading, writing)
    /// </summary>
    static class IOUtils
    {
        /// <summary>
        /// Reads initial data of selected modules by students from filename
        /// </summary>
        /// <param name="filename">Path to filename</param>
        /// <returns>A doubly linked list of selected modules by students </returns>
        public static GenericDoublyLinkedList<SelectedModule> ReadSelectedModules(string filename)
        {
            GenericDoublyLinkedList<SelectedModule> selectedModules =
            new GenericDoublyLinkedList<SelectedModule>();
            string line = null;
            try
            {
                using (StreamReader reader = new StreamReader(filename, Encoding.UTF8))
                {
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = line.Split(';');
                        int ID = Convert.ToInt32(parts[0]);
                        string nameOfModule = parts[1];
                        string studentSurname = parts[2];
                        string studentName = parts[3];
                        string group = parts[4];
                        // Create object
                        SelectedModule sm = new SelectedModule(ID, nameOfModule,
                         studentSurname,
                        studentName,
                         group);
                        // Avoid duplicates
                        if (!selectedModules.Contains(sm))
                            selectedModules.AddToEnd(sm);
                    }
                }

            }
            catch (Exception)
            {
                throw; // Rethrow exception (handled in method call)
            }
            return selectedModules;
        }

        /// <summary>
        /// Reads initial data of modules filename
        /// </summary>
        /// <param name="filename">Path to filename</param>
        /// <returns>A doubly linked list of modules </returns>
        public static GenericDoublyLinkedList<Module> ReadModules(string filename)
        {
            GenericDoublyLinkedList<Module> modules =
            new GenericDoublyLinkedList<Module>();
            string line = null;
            try
            {
                using (StreamReader reader = new StreamReader(filename, Encoding.UTF8))
                {
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = line.Split(';');
                        string nameOfModule = parts[0];
                        string instructorSurname = parts[1];
                        string instructorName = parts[2];
                        int credits = int.Parse(parts[3]);
                        Module m = new Module(nameOfModule, instructorSurname,
                        instructorName,
                        credits);
                        // Avoid duplicates
                        if (!modules.Contains(m))
                            modules.AddToEnd(m);
                    }
                }
            }
            catch (Exception)
            {
                throw; // Rethrow exception (handled in method call)
            }
            return modules;
        }
    }
}
