//Text file U10.txt contains information about students’ selected modules.
//The line contains the following data: name of the module, responsible lecturer surname, name, amount of credits, student surname, name, and group. The teacher may be responsible for a number of modules.
//Create a class SModule to store data about single selected module. Create a container class SModules to store all data about selected modules.
//Determine the modules of the lecturer, chosen by the most students.Make a student container of the specified lecturer (entered from keyboard). Sort the results by the module amount of credits and module name. 

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L2
{
    
    
    internal class Program
    {
        const string CFd = "U10.txt"; // Filename for input data text file 
        const string CFr = "Results.txt"; // Filename for result text file 
        const int Cn = 100; // Maximum number of modules
        static void Main(string[] args)
        {
            if (File.Exists(CFr))
            {
                File.Delete(CFr);
            }
            SModules Modules = new SModules(); // Container to store modules data 
            ReadModules(CFd, Modules);
            PrintModules(CFr, Modules, "Initial data");
            //Determining the modules of the lecturer, chosen by the most students
            string mostChosenLecturer = FindMostChosenLecturer(Modules);
            SModules mds = new SModules();
            for (int i = 0; i < Modules.GetCount(); i++)
            {
                SModule md = Modules.GetModule(i);
                if (md.GetTname() == mostChosenLecturer)
                {
                    mds.AddModule(md);
                }
            }
            PrintModules(CFr, mds, "Modules of the most chosen lecturer");
            //Making a student container of the specified lecturer
            //Sorting the results by the module amount of credits and module name
            Console.Write("Enter the name of the lecturer: ");
            string specifiedLecturer = Console.ReadLine();

            SModules r = CreateStudentContainerForLecturer(Modules, specifiedLecturer);

            r.SortMdsByCreditsAndModuleName();
            PrintModules(CFr, r, $"Modules of the lecturer: {specifiedLecturer}");
        }


        /// <summary>
        /// Reads data from intial data textfile to object collection
        /// </summary>
        /// <param name="fv">Filename for input data text file</param>
        /// <param name="Modules">Container to store modules data</param>
        static void ReadModules(string fv, SModules Modules)
        {
            using (StreamReader reader = new StreamReader(fv))
            {
                string line; // single line from text file
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split(';'); // line fragments (parts)
                    string smodule = parts[0];
                    string TnameSurname = parts[1];
                    int credits = int.Parse(parts[2]);
                    string SnameSurname = parts[3];
                    string group = parts[4];
                    SModule module = new SModule(smodule, TnameSurname, credits, SnameSurname, group);
                    Modules.AddModule(module);
                }
            }
        }

        //Print initial data.
        /// <summary>
        /// Prints the modules in the SModules object to a text file, along with a header and separator lines.
        /// </summary>
        /// <param name="fv">The file path of the text file to write to.</param>
        /// <param name="Modules">The SModules object containing the modules to print</param>
        /// <param name="top">The top line to be written before the module details</param>
        static void PrintModules(string fv, SModules Modules, string top)
        {
            using (StreamWriter fr = new StreamWriter(fv, true))
            {
                fr.WriteLine(top);
                fr.WriteLine("------------------------------------------------------------");
                fr.WriteLine("{0,-30} {1,-20} {2,-5} {3,-25} {4}", "ModuleName", "InstructorName", "Credits", "StudentName", "StudentGroup");
                fr.WriteLine("------------------------------------------------------------");

                // Writing module details for each module in the SelectedModules object
                for (int i = 0; i < Modules.GetCount(); i++)
                {
                    SModule md = Modules.GetModule(i);
                    // Writing module information in formatted columns
                    fr.WriteLine("{0,-30} {1,-20} {2,-5} {3,-25} {4}",
                        md.GetModule(), md.GetTname(), md.GetCredits(), md.GetSname(), md.GetGroup());
                }

                fr.WriteLine("------------------------------------------------------------\n");
            }
        }
        /// <summary>
        /// Counts the number of modules one teacher has
        /// </summary>
        /// <param name="Modules">The object container of the given modules</param>
        /// <param name="lecturer">Name and Surname of the lecturer</param>
        /// <returns></returns>
        static int CountLecturerStudents(SModules Modules, string lecturer)
        {
            int count = 0;
            for (int i = 0; i < Modules.GetCount(); i++)
            {
                SModule md = Modules.GetModule(i);
                if (md.GetTname() == lecturer)
                {
                    count++;
                }
            }

            return count;
        }
        /// <summary>
        /// Determining the modules of the lecturer, chosen by the most students
        /// </summary>
        /// <param name="Modules">The object container of the given modules</param>
        /// <returns></returns>
        static string FindMostChosenLecturer(SModules Modules)
        {
            int maxCount = 0;
            string mostChosenLecturer = "";

            for (int i = 0; i < Modules.GetCount(); i++)
            {
                SModule md = Modules.GetModule(i);
                string lecturer = md.GetTname();
                int lecturerCount = CountLecturerStudents(Modules, lecturer);

                if (lecturerCount > maxCount)
                {
                    maxCount = lecturerCount;
                    mostChosenLecturer = lecturer;
                }
            }

            return mostChosenLecturer;
        }
        /// <summary>
        /// Making a student container of the specified lecturer
        /// </summary>
        /// <param name="Modules">The object container of the given modules</param>
        /// <param name="lecturer">Name and Surname of the selected lecturer</param>
        static SModules CreateStudentContainerForLecturer(SModules Modules, string lecturer)
        {
            SModules lecturerModules = new SModules();

            for (int i = 0; i < Modules.GetCount(); i++)
            {
                SModule md = Modules.GetModule(i);
                if (md.GetTname() == lecturer)
                {
                    lecturerModules.AddModule(md);
                }
            }
           
            return lecturerModules;
        }
    }
}