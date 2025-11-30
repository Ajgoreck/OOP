using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PW3
{
    public partial class Main : Form
    {
        /// <summary>
        /// Disable (enable) text input, Save menu and menu items for task execution
        /// </summary>
        public void ToggleControls(bool enabled = false)
        {
            saveToolStripMenuItem.Enabled = enabled;
            task1FindTwoOldestToolStripMenuItem.Enabled = enabled;
            task2RequireValidationToolStripMenuItem.Enabled = enabled;
            task3CountAggressiveToolStripMenuItem.Enabled = enabled;
            task4SpecialCareToolStripMenuItem.Enabled = enabled;
            listAnimals.Items.Clear();
        }
        public void DisplayRegisterToListBox(string header, bool supplyHeaders, Register register)
        {
            listAnimals.Items.Add(header);
            if (supplyHeaders)
            {
                string headerFormat = string.Format("Database: {0,-12}",
                register.DatabaseName);
                listAnimals.Items.Add(headerFormat);
            }
            // Table header
            listAnimals.Items.Add(new string('-', 102));
            string tableHeader = string.Format
            ("| {0,5} | {1, 6} | {2,-10} | {3,-12} | {4,-8} | {5,-8} | {6} | {7} |",
            "Type", "ID", "Name", "Breed", "Birth Date", "Gender", "Vaccination", "Aggressive");
            listAnimals.Items.Add(tableHeader);
            listAnimals.Items.Add(new string('-', 102));

            for (int i = 0; i < register.Count(); i++)
            {
                Animal a = register.Get(i);
                // usage of overriden method ToString
                listAnimals.Items.Add(a.ToString());
            }
            listAnimals.Items.Add(new string('-', 102));
        }
    }
}
