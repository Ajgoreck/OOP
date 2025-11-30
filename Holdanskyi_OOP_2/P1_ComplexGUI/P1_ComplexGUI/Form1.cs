using System;
using System.IO;
using System.Windows.Forms;

namespace P1_ComplexGUI
{
    public partial class Form1 : Form
    {
        const string CFd = "Students.txt";    // data filename 
        const string CFr = "Results.txt";     // result filename 
        const int CnG = 10;                   // maximum number of evaluations 
        private Grade[] Grades;               // Array of grades 
        const int CMax = 100;                 // Maximum number of students 
        private int n;                        // Actual number of students 
        private ArrayofStudents Students;

        public Form1()
        {
            InitializeComponent();

            ArrayofGrades grade = new ArrayofGrades();
            
            n = 0;
            // Pre-defined values (from 10 to 1) of knowledge evaluation system 
            Grades = new Grade[CnG]
            {
                new Grade(10,"Perfect"),
                new Grade(9, "Very well"),
                new Grade(8, "Well"),
                new Grade(7, "Average"),
                new Grade(6, "Satisfactory"),
                new Grade(5, "Weak"),
                new Grade(4, "Unsatisfactory"),
                new Grade(3, "Unsatisfactory"),
                new Grade(2, "Unsatisfactory"),
                new Grade(1, "Unsatisfactory")
            };

            for(int i = 0; i < Grades.Length; i++) grade.AddGrade(Grades[i]);

            listBox1.Items.Clear();
            button2.Enabled = false;
            button3.Enabled = false;
            groupBox1.Controls.Add(radioButton1);
            groupBox1.Controls.Add(radioButton2);
            // Set default checked value to 'Male' 
            RadioButton rb = groupBox1.Controls[0] as RadioButton;
            rb.Checked = true;
            DisplayGrades(listBox1, grade);
            // First item is selected by default (indexing is from 0) 
            listBox1.SelectedIndex = 0;
            listBox1.Enabled = false;
            groupBox1.Enabled = false;

            Students = new ArrayofStudents();
        }

        /// <summary> 
        /// Reads initial data to object collection Students (n) 
        /// </summary> 
        /// <param name="filename">Name of initial data file</param> 
        /// <param name="Students">Student data (object collection)</param> 
        /// <param name="n">Actual number of students</param> 
        private void ReadStudents(string filename, ArrayofStudents Students, ref int n)
        {
            using (StreamReader reader = new StreamReader(filename))
            {
                string line = null;
                int i = 0;
                while ((line = reader.ReadLine()) != null && (i < CMax))
                {
                    string[] parts = line.Split(';');
                    string name = parts[0];
                    int grade = Convert.ToInt32(parts[1]);
                    Gender gender;
                    Enum.TryParse(parts[2], out gender); //tries to convert value to enum 
                    Student s = new Student(name, grade, gender);
                    Students.AddStudent(s);
                    i++;
                }
                n = i;
            }
        }

        /// <summary> 
        /// Prints data of object collection Students(n) to separate result file  
        /// </summary> 
        /// <param name="fv">Name of result file</param> 
        /// <param name="Students">Student data (object collection)</param> 
        /// <param name="count">Actual number of students</param> 
        private void PrintStudents(string fv, ArrayofStudents Students, int count)
        {
            const string top =
            "-------------------------------------\n" +
            " No. Surname and Name Grade  Gender \n" +
            "-------------------------------------";
            using (StreamWriter writer = new StreamWriter(fv, false))
            {
                writer.WriteLine(top);
                for (int i = 0; i < count; i++)
                    writer.WriteLine("{0, 3} {1, 3}", i + 1, Students.GetStudent(i).ToString());
                writer.WriteLine("-----------------------------------\n");
            }
        }

        /// <summary> 
        /// Displays contents of object collection G to ListBox LB 
        /// </summary> 
        /// <param name="LB">ListBox control</param> 
        /// <param name="G">Knowledge evaluation system (object collection)</param> 
        private void DisplayGrades(ListBox LB, ArrayofGrades G)
        {
            for (int i = 0; i < G.GetCount(); i++)
            {
                LB.Items.Add(G.GetGrade(i).ToString());
            }
        }

        /// <summary> 
        /// Gets selected gender from provided choices 
        /// </summary> 
        /// <param name="genders">Gender display control (GroupBox)</param> 
        /// <returns>Selected Gender as enumerator</returns> 
        private Gender GetSelectedGender(GroupBox genders)
        {
            // Call default enum constructor 
            Gender selectedGender = new Gender();
            foreach (RadioButton rb in genders.Controls)
            {
                if (rb.Checked)
                {
                    string genderStr = rb.Text;
                    Enum.TryParse(genderStr, out selectedGender);
                }
            }
            return selectedGender;
        }

        /// <summary> 
        /// Calculates how many students were evaluated by selected filter parameters 
        /// </summary> 
        /// <param name="Students">Student data (object collection)</param> 
        /// <param name="count">Actual number of students</param> 
        /// <param name="gender">Selected gender (filter)</param> 
        /// <param name="grade">Selected grade (filter)</param> 
        /// <returns>Number of students who were evaluated by selected filter parameters</returns> 
        private int Calculate(ArrayofStudents Students, int count, Gender gender, int grade)
        {
            int unicIndex = 12;
            int[] uniqueNamesInd = new int[count];
            int howMany = 0;
            for (int i = 0; i < count; i++)
            {
                if ((Students.GetStudent(i).Gender == gender) && (Students.GetStudent(i).Grade == grade)) 
                {
                    for (int j = 0; j < count; j++)
                    {
                        if (Students.GetStudent(i).NameS == Students.GetStudent(j).NameS && j != i)
                        {
                            if (uniqueNamesInd[j] != 12)
                            {
                                howMany--;
                                uniqueNamesInd[j] = unicIndex;
                                uniqueNamesInd[i] = unicIndex;
                            }
                        }
                    }
                    howMany++;
                }       
            }
            return howMany;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        /// <summary> 
        /// 'Read' button commands  
        /// </summary> 
        /// <param name="sender"></param> 
        /// <param name="e"></param> 
        private void button1_Click(object sender, EventArgs e)
        {
            ReadStudents(CFd, Students, ref n);
            button2.Enabled = true;
        }

        /// <summary> 
        /// 'Print' button commands 
        /// </summary> 
        /// <param name="sender"></param> 
        /// <param name="e"></param> 
        private void button2_Click(object sender, EventArgs e)
        {
            
            PrintStudents(CFr, Students, n);
            // Load contents from result file to RichTextBox 
            richTextBox1.LoadFile(CFr, RichTextBoxStreamType.PlainText);
            button3.Enabled = true;
            listBox1.Enabled = true;
            groupBox1.Enabled = true;
        }

        /// <summary> 
        /// 'Calculate' button commands 
        /// </summary> 
        /// <param name="sender"></param> 
        /// <param name="e"></param> 
        private void button3_Click(object sender, EventArgs e)
        {
            
            Gender selectedGender = GetSelectedGender(groupBox1);
            int selectedLbIndex = listBox1.SelectedIndex;
            // Check for valid selected item in ListBox 
            if (selectedLbIndex != -1)
            {
                int selectedGrade = Grades[selectedLbIndex].EvalGrade;
                int howMany = Calculate(Students, n, selectedGender, selectedGrade);
                label3.Text = "Number of students found: " + Convert.ToString(howMany);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
