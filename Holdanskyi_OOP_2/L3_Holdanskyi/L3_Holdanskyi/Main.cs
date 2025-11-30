//----------------------------------------------------------------------------------------------------------------------------
//Task
//Data about players of many football teams is given in many separate textiles. First line holds the name of football
//team.Other lines store the following data about players: surname, name, shirt number, position (defender, midfielder, forward), scored goals in season.
//1) Find football team whose players scored the most goals. Display: name of football team, total scored goals of all players in team. If multiple such football teams exist, find all.
//2) Create a container of players from all teams whose scored goals is in range [v-a; v+b] where v is the average
//of scored goals for one player in team (result container). a, b values are entered from keyboard
//3) Sort result container by surname, name alphabetically and shirt number in descending order.
//4) Remove all players of position P (selected as one value only from predefined choices).
//Operation is executed in result container.
//5) Insert data to result container of new players who scored more goals than G (value specified from keyboard).
//Data of result container must remain sorted (extra sorting methods should not be implemented, existing sorting
//methods should not be called again). Data of new players to be inserted is prepared in a separate text file
//NewPlayers.txt (first line holds the name of football team).
//-------------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace L3_Holdanskyi
{
    public partial class Main : Form
    {
        // Initial data (associative container: Dictionary)
        private Dictionary<string, MyLinkedList> Data;
        
        // Result container(Linked List)
        MyLinkedList NewContainer;

        // Interface methods
        public void NewContainerStart() { NewContainer.Start(); }
        public bool NewContainerExists() { return NewContainer.Exists(); }
        public void NewContainerNext() { NewContainer.Next(); }
        public Player NewContainerData() { return NewContainer.GetData(); }
        //-------------------------------------------
        public MyLinkedList ReturnContainer() { return NewContainer; }
        //--------------------------------------------

        public Main()
        {
            InitializeComponent();
            ToggleControls();
            SetStatus("Open folder to read data");
        }

        /// <summary>
        /// Opens and Display Initial data(players from two teams)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 'OK' button is clicked (Browse for folder)
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    Data = IOUtils.Read(folderBrowserDialog1.SelectedPath);
                    if (Data.Count != 0)
                    {
                        ToggleControls(true);
                        Display("Initial data", Data);
                        SetStatus("Initial data successfully read");
                    }
                    else
                    {
                        SetStatus("Please choose another folder");
                    }
                }
                catch (Exception)
                {
                    SetStatus("Files in data folder are not of correct format.");
                }
            }
        }

        /// <summary>
        /// Task1: Find football team whose players scored the most goals
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void task1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string Team = TaskUtils.TeamWithMoreGoals(Data);
            Results.Items.Add(Team);
        }

        /// <summary>
        /// Task2: Creates a container of players from all teams whose scored goals is in range
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void task2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int a = Convert.ToInt32(AtextBox.Text);
            int b = Convert.ToInt32(BtextBox.Text);
            NewContainer = TaskUtils.GoalsInRange(Data, a, b);
            Display("Players who scored number of goals in the define range", NewContainer);
            SetStatus("Result container created succesfully.");
        }

        /// <summary>
        /// Task3: Sorts result container by surname, name alphabetically and shirt number in descending order.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void task3SortToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NewContainer.Sort();
            Display("Sorted container", NewContainer);
            SetStatus("Result container sorted succesfully.");
        }

        /// <summary>
        /// Remove all players of position P (selected as one value only from predefined choices)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void task4RemoveToolStripMenuItem_Click(object sender, EventArgs e)
        {
        Main:
            // Interaction mechanism to pass values between different forms
            RemoveForm removeForm = new RemoveForm(this);
            removeForm.Show();
        }

        /// <summary>
        /// Task5: Insert data to result container of new players who scored more goals than G
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void task5InsertToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int g = Convert.ToInt32(GtextBox.Text);
            openFileDialog1.Title = "Open data file for insertion";
            openFileDialog1.FileName = "";
            openFileDialog1.Filter = "Text Files|*.txt";
            // Choose file
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // File name for file of insertion
                string File = openFileDialog1.FileName;
                Dictionary <string, MyLinkedList> Insertion = IOUtils.ReadForInsertion(File);
                // Create a try-catch block for methods potentially raising an exception
                try
                {
                    Display("Third team", Insertion);
                    TaskUtils.Insert(Insertion,ref NewContainer, g);
                    Display("Final Result Container with inserted data:", NewContainer);
                    SetStatus("Insert to sorted operation successfull.");
                }
                catch (Exception)
                {
                    SetStatus("No data for insertion is supplied");
                }
            }
        }

        //Saves form
        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Title = "Save your results";
            saveFileDialog1.FileName = "";
            saveFileDialog1.Filter = "Text Files|*.txt|Word Documents|*.doc";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Filename for result log file
                string FileResults = saveFileDialog1.FileName;
                using (StreamWriter writer = new StreamWriter(FileResults, false,
               Encoding.GetEncoding(1257)))
                {
                    // Save contents from ListBox to a seperate results file
                    foreach (string item in Results.Items)
                    {
                        writer.WriteLine(item.ToString());
                    }
                }
                SetStatus("Result log file created succesfully.");
            }
        }

        //Closes form
        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
