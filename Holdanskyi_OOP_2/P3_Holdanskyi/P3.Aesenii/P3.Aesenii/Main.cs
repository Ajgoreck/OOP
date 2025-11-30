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

namespace PW3
{
    public partial class Main : Form
    {
        // Chosen file names
        private string FileData; // OpenFileDialog
        private string FileResults; // SaveFileDialog
        private Register InitialRegister; // Initial data register of animals
        private Register RequireVaccinationRegister;
        private Register NeedSpecialCareRegister;
        public Main()
        {
            InitializeComponent();
            ToggleControls();
            statusStrip1.Items[0].Text = "Open file to read data";
            InitialRegister = new Register(); // Allocate memory for register
            NeedSpecialCareRegister = new Register();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Open initial file of animal data";
            openFileDialog1.FileName = "";
            openFileDialog1.Filter = "Text Files|*.txt|Word Documents|*.doc";
            // Data file
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                FileData = openFileDialog1.FileName;
                InitialRegister = IOUtils.Read(FileData);
                statusStrip1.Items[0].Text = "Initial data succesfully read";
                ToggleControls(true);
                DisplayRegisterToListBox("Animals (initial)", true, InitialRegister);
            }
            else if (InitialRegister.Count() == 0)
            {
                statusStrip1.Items[0].Text = "Could not read initial data";
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Title = "Save your results";
            saveFileDialog1.FileName = "";
            saveFileDialog1.Filter = "Text Files|*.txt|Word Documents|*.doc";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                FileResults = saveFileDialog1.FileName;
                using (StreamWriter writer = new StreamWriter(FileResults, false, Encoding.GetEncoding(1257)))
                {
                    // Save contents from ListBox (listLecturers) to a seperate results file
                    foreach (string item in listAnimals.Items)
                    {
                        writer.WriteLine(item.ToString());
                    }
                    writer.WriteLine();
                    if (NeedSpecialCareRegister.Count() != 0)
                    {
                        writer.WriteLine("File: " + IOUtils.CCSV + " created.");
                    }
                    else
                    {
                        writer.WriteLine("File: " + IOUtils.CCSV + " not created.");
                    }
                }
                statusStrip1.Items[0].Text = "Results succesfully saved to a seperate text file.";
            }
        }

        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void task1FindTwoOldestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            listAnimals.Items.Add("\n");
            listAnimals.Items.Add("Two oldest animals in register:\n");
            listAnimals.Items.Add(new string('-', 102));
            string tableHeader = string.Format
            ("| {0,5} | {1, 6} | {2,-10} | {3,-12} | {4,-8} | {5,-8} | {6} | {7} |",
            "Type",
            "ID",
            "Name",
            "Breed",
            "Birth Date",
            "Gender",
            "Vaccination",
            "Aggressive");
            listAnimals.Items.Add(tableHeader);
            listAnimals.Items.Add(new string('-', 102));
            Animal Oldest1, Oldest2;
            if (InitialRegister.TwoOldestAnimals(out Oldest1, out Oldest2))
            {
                string Oldest1Format = string.Format("{0} ", Oldest1.ToString());
                string Oldest2Format = string.Format("{0} ", Oldest2.ToString());
                listAnimals.Items.Add(Oldest1Format);
                listAnimals.Items.Add(Oldest2Format);
                listAnimals.Items.Add(new string('-', 102));
                statusStrip1.Items[0].Text = "Two oldest animals succesfully found";
            }
            else
            {
                listAnimals.Items.Add("Two oldest animals were not found");
                statusStrip1.Items[0].Text = "Two oldest animals were not found";
            }
        }

        private void task2RequireValidationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            listAnimals.Items.Add("\n");
            RequireVaccinationRegister = InitialRegister.RequireVaccination();
            // Deep copy approach
            //RequireVaccinationRegister = new Register(InitialRegister);
            //RequireVaccinationRegister = TaskUtils.RequireVaccination(RequireVaccination);
            if (RequireVaccinationRegister.Count() != 0)
            {
                // Display animal data (Without header info)
                DisplayRegisterToListBox("Animals that require vaccination", false,
                RequireVaccinationRegister);
                statusStrip1.Items[0].Text =
               "List of animals that require vaccination successfully created.";
            }
            else
            {
                listAnimals.Items.Add("No animals that require vaccination are found");
                statusStrip1.Items[0].Text = "No animals that require vaccination are found";
            }
        }

        private void task3CountAggressiveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            listAnimals.Items.Add("\n");
            int numberOfAggresiveDogs = InitialRegister.CountAggresiveDogs();
            string numberOfAggresiveDogs_format =
            string.Format("Number of aggressive dogs in animal database: {0} ",
            numberOfAggresiveDogs.ToString());
            listAnimals.Items.Add(numberOfAggresiveDogs_format);
            statusStrip1.Items[0].Text = numberOfAggresiveDogs_format;

        }

        private void task4SpecialCareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            listAnimals.Items.Add("\n");
            // Temporary registers (for cats and dogs)
            Register SpecialCareDogs = new Register();
            InitialRegister.NeedSpecialCareOfType(typeof(Dog), ref SpecialCareDogs);
            SpecialCareDogs.Sort(); //Sort routine for dogs (built-in method from C# List)
            Register SpecialCareCats = new Register();
            InitialRegister.NeedSpecialCareOfType(typeof(Cat), ref SpecialCareCats);
            SpecialCareCats.Sort();
            Register SpecialCarePigs = new Register();
            InitialRegister.NeedSpecialCareOfType(typeof(Pig), ref SpecialCareCats);
            SpecialCarePigs.Sort();
            // Sort routine for cats (built-in method from C# List)
                                    // Combine both registers (maintain sort order)
            NeedSpecialCareRegister.AddRange(SpecialCareDogs);
            NeedSpecialCareRegister.AddRange(SpecialCareCats);
            NeedSpecialCareRegister.AddRange(SpecialCarePigs);
            if (NeedSpecialCareRegister.Count() != 0)
            {
                // Display animal data (Without header info)
                DisplayRegisterToListBox("Animals that require special care", false, NeedSpecialCareRegister);
                statusStrip1.Items[0].Text = "List of animals that require special care succesfully created.";
                IOUtils.WriteToCSV(IOUtils.CCSV, false, NeedSpecialCareRegister);
            }
            else
            {
                listAnimals.Items.Add("No animals that require special care are found");
                statusStrip1.Items[0].Text = "No animals that require special care are found";
            }
        }

        private void Main_Load(object sender, EventArgs e)
        {

        }
    }
}
