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

namespace P2_Holdanskyi
{
    public partial class Form1 : Form
    {
        // Header element
        string moduleName;
        // Container object for student initial data
        ArrayOfStudents Students;
        // Container object (results)
        ArrayOfStudents ResultContainer;
        // Chosen file names
        private string File1;
        private string FileResults;
        // Filter (Task3)
        private int X;

        public Form1()
        {
            InitializeComponent();
            ToggleControls();
            Students = new ArrayOfStudents();
            ResultContainer = new ArrayOfStudents();
            listBox1.Items.Clear();
        }

        /// <summary>
        /// Disable (enable) text input, Save menu and menu items for task execution
        /// </summary>
        private void ToggleControls(bool enabled = false)
        {
            textBox1.Enabled = enabled;
            saveToolStripMenuItem.Enabled = enabled;
            task1AverageToolStripMenuItem.Enabled = enabled;
            task2ToolStripMenuItem.Enabled = enabled;
            task3NewContainerToolStripMenuItem.Enabled = enabled;
        }

        /// <summary>
        /// Method for reading initial data from .txt file to container Students
        /// </summary>
        /// <param name="filename">Name of the file</param>
        /// <param name="header">Header element i.e. name of the module</param>
        /// <param name="Students">Container of student data</param>
        private void ReadStudents(string filename, out string header, ArrayOfStudents Students)
        {
            using (StreamReader reader = new StreamReader(filename))
            {
                string line = null;
                int i = 0;
                header = reader.ReadLine().Trim();
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split(';');
                    string name = parts[0];
                    int L1 = Convert.ToInt32(parts[1]);
                    int L2 = Convert.ToInt32(parts[2]);
                    int L3 = Convert.ToInt32(parts[3]);
                    int L4 = Convert.ToInt32(parts[4]);
                    Student s = new Student(name, L1, L2, L3, L4);
                    Students.Add(s);
                }
            }
        }

        /// <summary>
        /// Method for displaying student container Students data to screen using table format
        /// </summary>
        /// <param name="header">Header</param>
        /// <param name="LB">Listbox control</param>
        /// <param name="Students">Container of student data</param>
        private void DisplayStudentToGui(string header, ListBox LB, ArrayOfStudents Students)
        {
            LB.Items.Add(header);
            LB.Items.Add("---------------------------------------------------");
            LB.Items.Add(" Name, Surname L1 L2 L3 L4 Average");
            LB.Items.Add("---------------------------------------------------");
            for (int i = 0; i < Students.Count; i++)
            {
                Student s = Students.Get(i);
                LB.Items.Add(s.ToString());
            }
            LB.Items.Add("---------------------------------------------------");
        }

        /// <summary>
        /// Open menu click handling
        /// </summary>
        private void openToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Open initial data file";
            openFileDialog1.FileName = "";
            openFileDialog1.Filter = "Text Files|*.txt|Word Documents|*.doc";
            // First file
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                File1 = openFileDialog1.FileName;
                ReadStudents(File1, out moduleName, Students);
                ToggleControls(true);
                DisplayStudentToGui("Students from module: " + moduleName, listBox1, Students);
            }
        }
        /// <summary>
        /// Task1: method calculates
        /// total average (including evaluations of all labs) of all students for the given module
        /// </summary>
        /// <param name="S">Container of student data</param>
        /// <returns>Total average of lab work evaluation</returns>
        private double Task1Average(ArrayOfStudents S)
        {
            double result = 0.0f;
            for (int i = 0; i < S.Count; i++)
            {
                Student s = S.Get(i);
                double studentAverage = (s.L1 + s.L2 + s.L3 + s.L4) / 4.0;
                result += studentAverage;
            }
            if (S.Count != 0)
            {
                result = result / S.Count;
            }
            else
            {
                result = 0.0f;
            }
            return result;
        }

        private void task1AverageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("\n");
            double task1_TotalAverage = Task1Average(Students);
            string format_task1_TotalAverage = string.Format("Total average (all lab works): {0,6:f2}",
            task1_TotalAverage);
            listBox1.Items.Add(format_task1_TotalAverage);
        }

        /// <summary>
        /// Finds first best student (highest average of all labs)
        /// </summary>
        /// <param name="S">Container of student data</param>
        /// <returns>index of first best student</returns>
        private int Task2BestStudent(ArrayOfStudents S)
        {
            int minIndex = 0;
            double maxValue = double.MinValue;
            for (int i = 0; i < S.Count; i++)
            {
                Student s = S.Get(i);
                double studentAverage = (s.L1 + s.L2 + s.L3 + s.L4) / 4.0;
                if (studentAverage > maxValue)
                {
                    maxValue = studentAverage;
                    minIndex = i;
                }
            }
            return minIndex;
        }

        /// <summary>
        /// Task2 menu click event handling
        /// </summary>
        private void task2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("\n");
            int minIndex = Task2BestStudent(Students);
            string format_task2_BestStudent = string.Format("Best student (highest average): {0}",
            Students.Get(minIndex).ToString());
            listBox1.Items.Add(format_task2_BestStudent);
        }

        /// <summary>
        /// Creates new container (deep copy) with students of L1 > X
        /// </summary>
        /// <param name="S">Container of student data</param>
        /// <param name="NewCollection">Container of student (L1 > X) data</param>
        /// <param name="X"> Evaluation threshold for L1</param>
        private void Task3NewContainer(ArrayOfStudents S, ref ArrayOfStudents ResultContainer, int X)
        {
            for (int i = 0; i < S.Count; i++)
            {
                Student s = S.Get(i);
                if (s.L1 > X)
                {
                    // Perform Deep copying
                    Student newS = new Student(s);
                    //Student newS = new Student(s.NameSurname, s.L1, s.L2, s.L3, s.L4);
                    ResultContainer.Add(newS);
                }
            }
        }
        /// <summary>
        /// Only numbers are allowed for Text input (required for Task3)
        /// </summary>
        private void txtL1_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
        /// <summary>
        /// Task3 menu click event handling
        /// </summary>
        private void task3NewContainerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() == "") { MessageBox.Show("Please enter X value"); }
            else
            {
                X = Convert.ToInt32(textBox1.Text);
                // Validation: check if X is range [0;10]
                if (X >= 0 && X <= 10)
                {
                    Task3NewContainer(Students, ref ResultContainer, X);
                    // Sort results
                    ResultContainer.Sort();
                    // Check for empty container
                    if (ResultContainer.Count != 0)
                    {
                        listBox1.Items.Add("\n");
                        string formatHeader = string.Format("Students (new container) with L1 > {0}" +
                        "sorted by L1 in descending order", X);
                        DisplayStudentToGui(formatHeader, listBox1, ResultContainer);
                    }
                    else
                    {
                        string format_task3_BestStudent =
                        string.Format("No students with L1 > {0} were found", X);
                        listBox1.Items.Add(format_task3_BestStudent);
                    }
                }
                else { MessageBox.Show("Invalid X value"); }
            }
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
                using (StreamWriter writer = new StreamWriter(FileResults, false, Encoding.UTF8))
                {
                    // Save contents from ListBox (listStudents) to a seperate result file
                    foreach (string item in listBox1.Items)
                    {
                        writer.WriteLine(item.ToString());
                    }
                }
            }
        }
        /// <summary>
        /// Close menu click event handling
        /// </summary>
        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
