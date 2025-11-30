using P5;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace P5_Ihor
{
    public partial class Main : Form
    {
        // Initial data
        // !!! Only 1 generic container class, 2 objects of different data type
        private GenericDoublyLinkedList<SelectedModule> SelectedModules;
        private GenericDoublyLinkedList<Module> Modules;
        // Chosen file names
        private string File1;
        private string File2;
        // Result file
        private string FileResults;
        // Data for Task1
        private GenericDoublyLinkedList<Instructor> Instructors;
        // Data for Task3
        private Instructor MostPopular;
        private GenericDoublyLinkedList<string> ModulesForInstructor;

        private GenericDoublyLinkedList<Statistics> statistics;
        /// Default constructor
        public Main()
        {
            InitializeComponent();
            ToggleControls();
            SetStatus("Select files to read data");
            // Allocate memory for both objects
            SelectedModules = new GenericDoublyLinkedList<SelectedModule>();
            Modules = new GenericDoublyLinkedList<Module>();
            Instructors = new GenericDoublyLinkedList<Instructor>();
            MostPopular = new Instructor();
            ModulesForInstructor = new GenericDoublyLinkedList<string>();
            statistics = new GenericDoublyLinkedList<Statistics>();
            TaskUtils.CreateStatistics(statistics);
        }

        /// <summary>
        /// Returns an enumerator for the statistics data.
        /// </summary>
        public IEnumerator<Statistics> DataEnumeratorStatistics()
        {
            return statistics.GetEnumerator();
        }

        /// <summary>
        /// Open: Students menu click event handling
        /// </summary>
        private void studentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Open initial data file: Students.txt";
            openFileDialog1.FileName = "";
            openFileDialog1.Filter = "Text Files|*.txt|Word Documents|*.doc";
            // First file: Selected modules
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                File1 = openFileDialog1.FileName;
                try
                {
                    SelectedModules = IOUtils.ReadSelectedModules(File1);
                    // Call generic display method
                    Display("Selected modules by students",
                     SelectedModule.Header(),
                    SelectedModules,
                     SelectedModule.Footer(),
                     false);
                    SetStatus("Succesfully read: Students.txt");
                    // Enable task execution
                    if (SelectedModules.Count != 0 &&
                     Modules.Count != 0)
                        ToggleControls(true);
                }
                catch (Exception)
                {
                    ToggleControls(false);
                    SetStatus("Error reading file: Students.txt. Try again.");
                }
            }
            TaskUtils.UpdateCounter(statistics, "Students");
        }

        /// <summary>
        /// Open: Modules menu click event handling
        /// </summary>
        private void modulesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Open initial data file: Modules.txt";
            openFileDialog1.FileName = "";
            openFileDialog1.Filter = "Text Files|*.txt|Word Documents|*.doc";
            //Modules file
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                File2 = openFileDialog1.FileName;
                try
                {
                    Modules = IOUtils.ReadModules(File2);
                    // Call generic display method
                    Display("Modules",
                     Module.Header(),
                    Modules,
                    Module.Footer(),
                    false);
                    SetStatus("Succesfully read: Modules.txt");
                    // Enable task execution
                    if (SelectedModules.Count != 0 && Modules.Count != 0)
                        ToggleControls(true);
                }
                catch (Exception)
                {
                    ToggleControls(false);
                    SetStatus("Error reading file: Modules.txt. Try again.");
                }
            }
            TaskUtils.UpdateCounter(statistics, "Modules");
        }

        /// <summary>
        /// Task1: menu click event handling
        /// </summary>
        private void task1CreateAListOfToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Instructors = TaskUtils.CreateUniqueInstructorList(Modules);
            // Call generic display method
            Display("Instructors (unique)",
            Instructor.Header(),
           Instructors,
            Instructor.Footer(),
            false);
            // Sort routine
            Instructors.Sort();
            Display("Instructors (unique), sorted by name and surname",
            Instructor.Header(),
           Instructors,
           Instructor.Footer(),
           false);
            SetStatus("List of instructors have been succesfully created.");
            TaskUtils.UpdateCounter(statistics, "Task1");
        }

        /// <summary>
        /// Task2: menu click event handling
        /// </summary>
        private void task2RemoveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Phase1: evaluate how many students selected a particular module
            TaskUtils.UpdateStudentSelected(SelectedModules, Modules);
            // Phase2: Remove instructors whose modules were not selected
            // Attempt to remove, when list of instructors have not been created
            if (Instructors.Count != 0)
            {
                TaskUtils.RemoveNotSelected(Instructors, Modules);
                if (Instructors.Count != 0)
                {
                    Display("Instructors (after removal)",
                    Instructor.Header(),
                   Instructors,
                   Instructor.Footer(),
                    false);
                    SetStatus("Removed instructors whose modules were not selected.");
                }
                // No instructors are left after remove operation
                else
                {
                    richtbInstructors.AppendText("List of instructors is empty (after removal).");
                    SetStatus("List of instructors is empty (after removal).");
                }
            }
            else
            {
                SetStatus("Remove operation cannot be executed.");
            }
            TaskUtils.UpdateCounter(statistics, "Task2");
        }

        /// <summary>
        /// Task3: menu click event handling
        /// </summary>
        private void task3MostPopularToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MostPopular = TaskUtils.InstructorWithMostModules(Modules);
            richtbInstructors.AppendText("\n");
            richtbInstructors.AppendText("Most popular instructor (surname, name): " +
            MostPopular.InstructorSurname + " " +
            MostPopular.InstructorName + " " + Environment.NewLine);
            SetStatus("Most popular instructor succesfully found.");
            TaskUtils.UpdateCounter(statistics, "Task3");
        }

        /// <summary>
        /// Task4: menu click event handling
        /// </summary>
        private void task4ListOfModulesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool found;
            ModulesForInstructor = TaskUtils.ModulesofInstructor(Modules, MostPopular, out found);
            if (found)
            {
                Display("Modules of most popular instructor",
                "\n--------------" +
                "\n| Module |" +
                "\n--------------\n",
                ModulesForInstructor,
               "--------------\n",
                true);
                SetStatus("Modules of most popular instructor found.");
            }
            else
            {
                richtbInstructors.AppendText("Please find most popular instructor first.");
                SetStatus("Please find most popular instructor first.");
            }
            TaskUtils.UpdateCounter(statistics, "Task4");
        }

        /// <summary>
        /// Save menu click event handling
        /// </summary>
        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Title = "Save your results";
            saveFileDialog1.FileName = "";
            saveFileDialog1.Filter = "Text Files|*.txt|Word Documents|*.doc";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                FileResults = saveFileDialog1.FileName;
                using (StreamWriter writer = new StreamWriter(FileResults, false,
               Encoding.GetEncoding(1257)))
                {
                    // Save contents from RichTextBox (richtbInstructors) to a seperate result file
                    foreach (string item in richtbInstructors.Lines)
                    {
                        writer.WriteLine(item.ToString());
                    }
                }
            }
        }

        /// <summary>
        /// Close menu click event handling
        /// </summary>
        private void closeToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Close();
        }

        private void informationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAbout temp = new FormAbout(this);
            temp.ShowDialog();
        }
    }
}
