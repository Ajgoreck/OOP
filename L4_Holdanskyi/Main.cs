using P5;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace L4_Holdanskyi
{
    public partial class Main : Form
    {
        // Initial data  
        // !!! Only 1 generic container class, 2 objects of different data type 
        private GenericDoublyLinkedList<Player> Players;
        private GenericDoublyLinkedList<Oficial> Oficials;

        //Data files
        private string File1;
        private string File2;
        // Result file
        private string FileResults;
        //DoublyLinkedList for Task 1
        private GenericDoublyLinkedList<Team> Teams;
        //DoublyLinkedList for Task2
        private GenericDoublyLinkedList <SinglePlayer> SinglePlayers;
        //DoublyLinkedList for information
        private GenericDoublyLinkedList<Statistics> statistics;
        public Main()
        {
            InitializeComponent();
            ToggleControls();
            SetStatus("Select files to read data");
            // Allocate memory for both objects 
            Players = new GenericDoublyLinkedList<Player>();
            Oficials = new GenericDoublyLinkedList<Oficial>();
            Teams = new GenericDoublyLinkedList<Team>();
            SinglePlayers = new GenericDoublyLinkedList<SinglePlayer>();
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
        /// Open: Players menu click event handling 
        /// </summary> 
        private void playersToolStripMenuItem_Click(object sender, EventArgs e)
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
                    Players = IOUtils.ReadPlayers(File1);
                    // Call generic display method 
                    Display("Selected modules by students",
                             Player.Header(),
                             Players,
                             Player.Footer(),
                             false);
                    SetStatus("Succesfully read: Students.txt");
                    // Enable task execution 
                    if (Players.Count != 0 &&
                        Oficials.Count != 0)
                        ToggleControls(true);

                }
                catch (Exception)
                {
                    ToggleControls(false);
                    SetStatus("Error reading file: Students.txt. Try again.");
                }
            }
            TaskUtils.UpdateCounter(statistics, "Players");
        }

        /// <summary> 
        /// Open: Oficial information menu click event handling 
        /// </summary> 
        private void characteristicsToolStripMenuItem_Click(object sender, EventArgs e)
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
                    Oficials = IOUtils.ReadOficial(File2);
                    // Call generic display method 
                    Display("Modules",
                            Oficial.Header(),
                            Oficials,
                            Oficial.Footer(),
                            false);
                    SetStatus("Succesfully read: Modules.txt");
                    // Enable task execution 
                    if (Players.Count != 0 && Oficials.Count != 0)
                        ToggleControls(true);
                }
                catch (Exception)
                {
                    ToggleControls(false);
                    SetStatus("Error reading file: Modules.txt. Try again.");
                }
            }
            TaskUtils.UpdateCounter(statistics, "Characteristics");
        }

        /// <summary>
        /// Task1: Finds players who scored number of goals in range
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void task1GoalsInRangeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int a = Convert.ToInt32(A.Text);
            int b = Convert.ToInt32(B.Text);
            Teams = TaskUtils.GoalsInRange(Players, Oficials, a, b);
            if (Teams.Count != 0)
            {
                Display("Container with players who scored goals in range:", Team.Header(), Teams, Team.Footer(), false);
                SetStatus("New container created.");
            }
            else
            {
                SetStatus("New container did not created, container is empty");
            }
            TaskUtils.UpdateCounter(statistics, "Task1");
        }

        /// <summary>
        /// Task2: Finds all players from each team who scored the least number of goals
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void task2TheLeastGoalsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SinglePlayers = TaskUtils.TheLeastGoals(Players, Oficials);
            if (SinglePlayers.Count != 0)
            {
                Display("Players with the least number of goals:", SinglePlayer.Header(), SinglePlayers, SinglePlayer.Footer(), false);
                SetStatus("Players successfully found.");
            }
            else
            {
                SetStatus("Players did not find");
            }
            TaskUtils.UpdateCounter(statistics, "Task2");
        }

        /// <summary>
        /// Provides information
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void informationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAbout temp = new FormAbout(this);
            temp.ShowDialog();
        }

        /// <summary>
        /// Saves results to .txt file
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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
        /// Closes the GUI
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
