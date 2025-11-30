using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace P5_Ihor
{
    /// <summary>
    /// Partial class: Main (for GUI)
    /// </summary>
    public partial class Main : Form
    {
        /// <summary>
        /// Disable (enable) text input, Save menu and menu items for task execution
        /// </summary>
        public void ToggleControls(bool enabled = false)
        {
            saveToolStripMenuItem.Enabled = enabled;
            task1CreateAListOfToolStripMenuItem.Enabled = enabled;
            task2RemoveToolStripMenuItem.Enabled = enabled;
            task3MostPopularToolStripMenuItem.Enabled = enabled;
            task4ListOfModulesToolStripMenuItem.Enabled = enabled;
        }
        /// <summary>
        /// Sets status of program
        /// </summary>
        /// <param name="message">Provided message</param>
        public void SetStatus(string message)
        {
            StatusStrip1.Items[0].Text = message;
        }

        /// <summary>
        /// Generic print method in table format
        /// </summary>
        /// <typeparam name="T">Generic data type parameter</typeparam>
        /// <param name="label">Note above table</param>
        /// <param name="tableHeader">Header portion of table</param>
        /// <param name="Data">Data to be printed (IEnumerable)</param>
        /// <param name="tableFooter">Footer portion of table</param>
        /// <param name="formatFlag">Indicator if extra format is need for table row</param>
        public void Display<T>(string label, string tableHeader,
        IEnumerable<T> Data, string tableFooter, bool formatFlag)
        where T : IComparable<T>, IEquatable<T>
        {
            richtbInstructors.AppendText("\n");
            richtbInstructors.AppendText(label);
            richtbInstructors.AppendText(tableHeader);
            // Printing conents: foreach (built in enumerator)
            foreach (T element in Data)
            {
                // Add formats if only 1 column is provided in results
                if (formatFlag)
                    richtbInstructors.AppendText("| " + element.ToString() + " | " +
                    Environment.NewLine);
                else
                    richtbInstructors.AppendText(element.ToString() + Environment.NewLine);
            }
            richtbInstructors.AppendText(tableFooter);
        }
    }
}
