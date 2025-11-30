using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace L3_Holdanskyi
{
    public partial class Main : Form
    {
        //Disable(enable) text input, Save menu and menu items for task execution
        public void ToggleControls(bool enabled = false)
        {
            saveToolStripMenuItem.Enabled = enabled;
            task1ToolStripMenuItem.Enabled = enabled;
            task2ToolStripMenuItem.Enabled = enabled;
            task3ToolStripMenuItem.Enabled = enabled;
            task4ToolStripMenuItem.Enabled = enabled;
            task5ToolStripMenuItem.Enabled= enabled;
            Results.Items.Clear();
            // Sets folder browse path to root of solution configuration (e.g. Debug)
            folderBrowserDialog1.SelectedPath = Application.StartupPath;    // here is some error
        }

        public void SetStatus(string message)
        {
            //statusStrip1.Items[0].Text = message;
        }

        /// <summary>
        /// Method for displaying Players data to screen using table format
        /// </summary>
        /// <param name="header">Chosen header</param>
        /// <param name="Data">Given associative container: Dictionary </param>
        public void Display(string header, Dictionary<string, MyLinkedList> Data)
        {
            Results.Items.Add(header);
            // Navigation in associative container of initial data
            foreach (KeyValuePair<string, MyLinkedList> pair in Data)
            {
                // Extract keys i.e. name of team as table headers
                string team = pair.Key;
                Results.Items.Add(new string('-', 12));
                string headerFormat = string.Format(" {0,-8} ", team);
                Results.Items.Add(headerFormat);
                Results.Items.Add(new string('-', 12));
                // Extract values (eplayers)
                MyLinkedList P = pair.Value;
                Results.Items.Add(new string('-', 70));
                string tableHeader = string.Format
                ("{0, -11} | {1, -12} | {2,-7} | {3,-12} | {4,-8}", "Surname", "Name", "Number", "Position", "Goals");
                Results.Items.Add(tableHeader);
                Results.Items.Add(new string('-', 70));
                for (P.Start(); P.Exists(); P.Next())
                {
                    Player p = P.GetData();
                    Results.Items.Add(p.ToString());
                }
                Results.Items.Add(new string('-', 70));
                string numElements = string.Format("Number of players: {0}",
                P.Count);
                Results.Items.Add(numElements);
            }
            Results.Items.Add("\n");
        }

        /// <summary>
        /// Writes contents about players to ListBox
        /// </summary>
        /// <param name="header">Note (label) above table</param>
        /// <param name="E">Linked list of players</param>
        public void Display(string header, MyLinkedList P)
        {
            Results.Items.Add(header);
            string tableHeader = string.Format
                    ("{0, -11} | {1, -12} | {2,-7} | {3,-12} | {4,-8}", "Surname", "Name", "Number", "Position", "Goals");
            Results.Items.Add(tableHeader);
            Results.Items.Add(new string('-', 70));
            for (P.Start(); P.Exists(); P.Next())
            {
                Player p = P.GetData();
                Results.Items.Add(p.ToString());
            }
            Results.Items.Add(new string('-', 70));
            Results.Items.Add("\n");
        }
    }
}
