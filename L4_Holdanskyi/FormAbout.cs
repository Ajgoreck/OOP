//Data about football players is provided. Create a list of football players who scored goals in
//range[v - a, v + b] where v is the average number of goals scored by one player per season (display: surname of player, name of player, name of team, scored goals).
//Find team(-s) players who scored the least goals (display: surname of player, name of player).
//Text file U20a.txt stores information about football players: surname of player, name of player, name of team.
//Text file U20b.txt stores official information about football player’s game characteristics: surname, name, scored goals per season.


using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace L4_Holdanskyi
{
    public partial class FormAbout : Form
    {
        private Main mainForm = null;

        /// <summary>
        /// Initializes a new instance of the FormAbout class with the specified calling form.
        /// </summary>
        /// <param name="callingfrom">The calling form (Form1).</param>
        public FormAbout(Form callingfrom)
        {
            mainForm = callingfrom as Main;
            InitializeComponent();
        }

        /// <summary>
        /// Loads the form
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FormAbout_Load(object sender, EventArgs e)
        {
            DataTable table = new DataTable();

            table.Columns.Add("Statistical names", typeof(string));
            table.Columns.Add("Count", typeof(int));

            var stats = mainForm.DataEnumeratorStatistics();

            while (stats.MoveNext())
            {
                table.Rows.Add(stats.Current.operation, stats.Current.count);
            }

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.DataSource = table;
        }

        /// <summary>
        /// Closes the GUI
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Provides pdf file of the task
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            VisitLink();
        }

        /// <summary>
        /// Supporting method for the link
        /// </summary>
        private void VisitLink()
        {
            linkLabel1.LinkVisited = true;
            System.Diagnostics.Process.Start("https://moodle.ktu.edu/pluginfile.php/420684/mod_resource/content/6/123_Tasks_L4.pdf");
        }

        /// <summary>
        /// Timer
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void timer1_Tick(object sender, EventArgs e)
        {
            time.Text = "Current Time:\n" + DateTime.Now.ToString("HH:mm:ss");
        }
    }
}
