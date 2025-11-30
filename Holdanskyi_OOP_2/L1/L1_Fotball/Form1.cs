//----------------------------------------------------------------------------------------------------------------------------
//Task
//Data about players in football team is given in two separate textiles. First line holds the name of football team. Other
//lines store the following data about players: surname, name, shirt number, position (defender, midfielder, forward), scored goals in season.
//1) Find football team whose players scored more goals? If multiple such teams exist, find both.
//2) Create a container of players from both teams whose scored goals is in range [v-a; v+b] where v is the average
//of scored goals for one player in team (result container). a, b values are entered from keyboard.
//3) Sort result container by surname, name alphabetically and shirt number in descending order.
//4) Remove all players who are defenders from result container.
//5) Insert data to result container of new players who scored more goals than G (value specified from keyboard).
//Data of result container must remain sorted (extra sorting methods should not be implemented, existing sorting
//methods should not be called again). Data of new players to be inserted is prepared in a separate text file
//NewPlayers.txt (first line holds the name of football team).
//-------------------------------------------------------------------------------------------------------------------------

using L1_Fotball;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.LinkLabel;

namespace L1_Fotball
{
    public partial class Form1 : Form
    {
        const string CFr = "Results.txt";
        // Header elements
        string teamName;
        string teamName1;
        string teamName2;
        // Container object for student initial data
        ArrayOfPlayers Team;
        ArrayOfPlayers Team1;
        ArrayOfPlayers Team2;
        // Container object (results)
        ArrayOfPlayers ResultContainer;
        private ArrayOfPlayers CopiedResultContainer;
        // Chosen file names
        private string File1;
        public Form1()
        {
            if (File.Exists(CFr)) { File.Delete(CFr); }
            InitializeComponent();
            ToggleControls();
            Team = new ArrayOfPlayers();
            Team1 = new ArrayOfPlayers();
            Team2 = new ArrayOfPlayers();
            ResultContainer = new ArrayOfPlayers();
            Results.Items.Clear();
            ArrayOfPlayers playersColection = new ArrayOfPlayers();
            // new
            CopiedResultContainer = new ArrayOfPlayers();
            string header = "";
        }

        /// <summary>
        /// Disable (enable) text input, Save menu and menu items for task execution
        /// </summary>
        private void ToggleControls(bool enabled = false)
        {
            WhichTeamScoredMoreToolStripMenuItem.Enabled = enabled;
            ContainerWithGoalsinRange.Enabled = enabled;
            sortToolStripMenuItem.Enabled = enabled;
            removeDefendersToolStripMenuItem.Enabled = enabled;
            insertToResultContainerToolStripMenuItem.Enabled =enabled;
        }

        /// <summary>
        /// Method for reading initial data from .txt file to container ArrayOfPlayers
        /// </summary>
        /// <param name="filename">Name of the file</param>
        /// <param name="header">Header element i.e. name of the module</param>
        /// <param name="Players">Container of players data</param>
        private void ReadPlayers(string filename, out string header, ArrayOfPlayers Players)
        {
            char[] delimiters = { ';', ' ', ',' };
            using (StreamReader reader = new StreamReader(filename))
            {
                string line = null;
                int i = 0;
                header = reader.ReadLine().Trim();
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);
                    string Name = parts[0];
                    string Surname = parts[1];
                    int Number = Convert.ToInt32(parts[2]);
                    Position position;
                    Enum.TryParse(parts[3], out position);
                    int Goals = Convert.ToInt32(parts[4]);
                    Player s = new Player(Name, Surname, Number, position, Goals);
                    Players.Add(s);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fv"></param>
        /// <param name="Players"></param>
        /// <param name="header"></param>
        static void PrintPlayers(string fv, ArrayOfPlayers Players, string header)
        {
            const string top = "-----------------------------------\n" +
            " Name  Surname   Number    Position   Goals\n" +
            "-------------------------------------------";
            using (StreamWriter fr = new StreamWriter(fv, true))
            {
                fr.WriteLine("\n " + header);
                fr.WriteLine(top);
                for (int i = 0; i < Players.Count; i++)
                {
                    Player player = Players.Get(i);
                    fr.WriteLine( player.ToString());
                }
                fr.WriteLine("-----------------------------------\n");
            }
        }

        /// <summary>
        /// Method for displaying Players data to screen using table format
        /// </summary>
        /// <param name="header">Header</param>
        /// <param name="LB">Listbox control</param>
        /// <param name="Players">Container of players data<</param>
        private void DisplayPlayersToGui(string header, ListBox LB, ArrayOfPlayers Players)
        {
            LB.Items.Add(header);
            LB.Items.Add("------------------------------------------------------");
            LB.Items.Add(" Name  Surname   Number    Position   Goals ");
            LB.Items.Add("------------------------------------------------------");
            for (int i = 0; i < Players.Count; i++)
            {
                Player s = Players.Get(i);
                LB.Items.Add(s.ToString());
            }
            LB.Items.Add("------------------------------------------------------");

        }

        /// <summary>
        /// Method for opening .txt file
        /// </summary>
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Open initial data file";
            openFileDialog1.FileName = "";
            openFileDialog1.Filter = "Text Files|*.txt|All Files|*.*";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                File1 = openFileDialog1.FileName;
                ReadPlayers(File1, out teamName, Team);
                ToggleControls(true);
                DisplayPlayersToGui("Players from team: " + teamName, Results, Team);
                PrintPlayers(CFr, Team, teamName);
            }
        }

        /// <summary>
        /// Method for opening second .txt file
        /// </summary>
        private void openFile2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Open initial data file";
            openFileDialog1.FileName = "";
            openFileDialog1.Filter = "Text Files|*.txt|All Files|*.*";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                File1 = openFileDialog1.FileName;
                ReadPlayers(File1, out teamName1, Team1);

                ToggleControls(true);
                DisplayPlayersToGui("Players from team: " + teamName1, Results, Team1);
                PrintPlayers(CFr, Team1, teamName1);
            }
        }

        /// <summary>
        /// Method for reading from third .txt file
        /// </summary>
        private void openFile3ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Open initial data file";
            openFileDialog1.FileName = "";
            openFileDialog1.Filter = "Text Files|*.txt|All Files|*.*";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                File1 = openFileDialog1.FileName;
                ReadPlayers(File1, out teamName2, Team2);
                PrintPlayers(CFr, Team2, teamName2);
                ToggleControls(true);
                //DisplayPlayersToGui("Players from team: " + teamName2, Results, Team2);
            }
        }

        /// <summary>
        /// ToolStripMenuItem for doing first task, finds which team scored more goals
        /// </summary>
        private void WhichTeamScoredMoreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Results.Items.Add("\n");
            string Steam = MoreGoals(teamName, teamName1, Team, Team1);
            Results.Items.Add(Steam);
        }

        /// <summary>
        /// Compute total sum of one team's goals
        /// </summary>
        /// <param name="players">Given players container(Team)</param>
        /// <returns></returns>
        private int Sum(ArrayOfPlayers players)
        {
            int sum=0;
            for(int i = 0; i < players.Count; i++)
            {
                Player p = players.Get(i);
                sum+=p.Goals;
            }
            return sum;
        }

        /// <summary>
        /// Determines which team's players have scored more goals
        /// </summary>
        /// <param name="teamName">First team name</param>
        /// <param name="teamName1">Second team name</param>
        /// <param name="Players1">First team(Array of players)</param>
        /// <param name="Players2">Second team(Array of players)</param>
        /// <returns></returns>
        private string MoreGoals(string teamName, string teamName1, ArrayOfPlayers Players1, ArrayOfPlayers Players2)
        {
            int Sum1 = Sum(Players1);
            int Sum2 = Sum(Players2);
            if (Sum1 > Sum2) 
            {
                return $"{teamName} scored more goals than {teamName1}: {Sum1}.";
            }
            else if (Sum1 < Sum2)
            {
                return $"{teamName1} scored more goals than {teamName}: {Sum2}.";
            }
            else { return $"Both team scored the same numbers of goals: {Sum1}."; }
        }

        /// <summary>
        /// Only numbers are allowed for Text input (required for Task3)
        /// </summary>
        private void txtL1_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        /// <summary>
        /// ToolStripMenuItem for doing second task, create a container of players from both teams whose scored goals is in range
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ContainerWithGoalsinRange_Click(object sender, EventArgs e)
        {
            Results.Items.Add("\n");
            GoalsInRange(Team, ref ResultContainer);
            GoalsInRange(Team1, ref ResultContainer);
            DisplayPlayersToGui("Players who scored number of goals in the define range", Results, ResultContainer);
        }

        /// <summary>
        /// Finds the average of goals scored by one team
        /// </summary>
        /// <param name="players">Given team(container)</param>
        /// <returns></returns>
        private double Average(ArrayOfPlayers players)
        {
            double avg = 0;
            int sum = Sum(players);
            avg = sum / players.Count;
            return avg;
        }

        /// <summary>
        /// Creates a container of players from the team whose scored goals is in range
        /// </summary>
        /// <param name="players">Given team(container)</param>
        /// <param name="ResultContainer">Result container</param>
        private void GoalsInRange(ArrayOfPlayers players, ref ArrayOfPlayers ResultContainer)
        {
            if (AtextBox.Text.Trim() == "")
            {
                Results.Items.Add ("Please enter A and B for the range.");
            }
            int a= Convert.ToInt32(AtextBox.Text);
            int b= Convert.ToInt32(BtextBox.Text);
            double avg=Average(players);
            for(int i = 0; i<players.Count; i++)
            {
                if (players.Get(i).Goals <= avg+b & players.Get(i).Goals >= avg+a)
                {
                    ResultContainer.Add(players.Get(i));    
                }
            }
        }

        /// <summary>
        /// ToolStripMenuItem for doing third task, sorting result container by surname, name alphabetically and shirt number in descending order.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void sortToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Results.Items.Add("\n");
            ResultContainer.Sort();
            DisplayPlayersToGui("Sorted Players from ResultContainer: " + "ResultContainer", Results, ResultContainer);
        }

        /// <summary>
        /// ToolStripMenuItem for doing fourth task, removing all players who are defenders from result container
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void removeDefendersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Results.Items.Add("\n");
            int count = 0;
            for(int i = 0;i<ResultContainer.Count;i++)
            {
                if(ResultContainer.Get(i).Position == Position.defender)
                {
                    ResultContainer.RemoveAt(i);
                    count++;
                }
            }
            if(count==0)
            {
                Results.Items.Add("There are no defenders in the container");
            }
            else
            {
                DisplayPlayersToGui("Removed defenders from ResultContainer:" + "ResultContainer", Results, ResultContainer);
            }
        }

        /// <summary>
        /// Inserting data to result container of new players who scored more goals than given number G
        /// </summary>
        /// <param name="ResultContainer">Result Container</param>
        /// <param name="Team2">One of the given teams(containers)</param>        
        private void Insert(ref ArrayOfPlayers ResultContainer, ArrayOfPlayers Team2)
        {
            int G = Convert.ToInt32(GtextBox.Text);
            int index;
            for(int i=0; i<Team2.Count; i++)
            {
                if(Team2.Get(i).Goals > G)
                {
                    index = ResultContainer.FindIndex(Team2.Get(i));
                    ResultContainer.Insert(index, Team2.Get(i));
                    //ResultContainer.Add(Team2.Get(i));
                }
            }
        }

        /// <summary>
        /// ToolStripMenuItem for doing fifth task, inserting data to result container of new players who scored more goals than given number
        /// </summary>
        private void insertToResultContainerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Results.Items.Add("\n");
            Insert(ref ResultContainer, Team2);
            DisplayPlayersToGui("Final ResultContainer with inserted data: " + "ResultContainer", Results, ResultContainer);
            PrintPlayers(CFr, ResultContainer, "Result container: ");
        }

        /// <summary>
        /// ToolStripMenuItem for closing program
        /// </summary>
        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
           Close();
        }

    }
}
