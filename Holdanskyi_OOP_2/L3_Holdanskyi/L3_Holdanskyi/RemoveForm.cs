using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace L3_Holdanskyi
{
    public partial class RemoveForm : Form
    {
        // Reference to main form
        private Main mainForm = null;

        public RemoveForm()
        {
            InitializeComponent();
        }

        // Copy constructor with parameters
        public RemoveForm(Form callingForm)
        {
            mainForm = callingForm as Main;
            InitializeComponent();
            // Fill in with choices for selection
            ChoicesForSelection(myCheckedListBox1);
        }

        // Get all different type of electronic devices for selection
        /// <param name="checkedList">CheckedLisBox (GUI component)</param>
        private void ChoicesForSelection(CheckedListBox checkedList)
        {
            checkedList.Items.Add(Position.defender);
            checkedList.Items.Add(Position.midfielder);
            checkedList.Items.Add(Position.forward);
        }
         
        // 'Cancel' button click handling
        private void Cancelbtn_Click(object sender, EventArgs e)
        {
            mainForm.SetStatus("Filter operation not executed");
            this.Close();
        }

        /// <summary>
        /// Removes from results container players, who have selected position
        /// </summary>
        /// <param name="myLinkedList">Result container</param>
        public void RemoveFromContainer (ref MyLinkedList myLinkedList)
        {
            string tempposition = myCheckedListBox1.SelectedItem.ToString();
            Position position;
            Enum.TryParse(tempposition, out position);
            for (myLinkedList.Start(); myLinkedList.Exists(); myLinkedList.Next())
            {
                Player P = myLinkedList.GetData();
                if (P.Position == position) 
                {
                    myLinkedList.Remove(P);
                }
            }
        }

        // 'OK' button click handling
        private void OKbtn_Click(object sender, EventArgs e)
        {
            string tempposition = myCheckedListBox1.SelectedItem.ToString();
            string header = "Removing position " + tempposition;
            MyLinkedList Temp = mainForm.ReturnContainer();
            RemoveFromContainer(ref Temp);
            mainForm.Display(header, Temp);
            mainForm.SetStatus("Players removed succesfully");
            this.Close();
        }
    }
}
