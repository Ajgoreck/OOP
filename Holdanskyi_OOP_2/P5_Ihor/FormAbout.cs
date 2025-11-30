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

namespace P5_Ihor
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

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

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

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormTask form = new FormTask();
            form.ShowDialog();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            time.Text = "Current Time:\n" + DateTime.Now.ToString("HH:mm:ss");
        }
    }
}
