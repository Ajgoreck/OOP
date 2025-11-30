using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P5
{
    /// <summary> 
    /// Data class for storing single player   
    /// Implemented interfaces: IComparable, IEquatable 
    /// </summary> 
    public class Player : IComparable<Player>, IEquatable<Player>
    {
        // Auto-properties 
        public string PlayerSurname { get; set; }
        public string PlayerName { get; set; }
        public string TeamName { get; set; }
        //public int Goals { get; set; }

        /// <summary> 
        /// Default constructor 
        /// </summary> 
        public Player() { }
        /// <summary> 
        /// Constructor with parameters 
        /// </summary> 
        /// <param name="InstructorSurname">New value of surname for instructor</param> 
        /// <param name="InstructorName">New value of name for instructor</param> 
        public Player(string InstructorSurname, string InstructorName, string teamName)//, int goals)
        {
            this.PlayerSurname = InstructorSurname;
            this.PlayerName = InstructorName;
            this.TeamName = teamName;
            //this.Goals = goals;
        }
        /// <summary> 
        /// Comparer: by surname and name of instructor 
        /// </summary> 
        /// <param name="other"></param> 
        /// <returns>1 if surname is greater than surname of other 
        /// or if both surnames are equal and name is less than name of other 
        /// -1 if surname is less than surname of other 
        /// or if both surnames are equal and name is greater than name of other 
        /// 0 is returned otherwise 
        /// </returns> 
        public int CompareTo(Player other)
        {
            int ip1 = String.Compare(PlayerSurname, other.PlayerSurname, StringComparison.CurrentCulture);
            int ip2 = String.Compare(PlayerName, other.PlayerName,
          StringComparison.CurrentCulture);
            if (ip1 > 0 || (ip1 == 0 && ip2 < 0))
                return 1;
            else if (ip1 < 0 || (ip1 == 0 && ip2 > 0))
                return -1;
            return 0;
        }

        /// <summary> 
        /// Equality check method for two instructors (overriden from Object class) 
        /// </summary> 
        /// <param name="mObject">Other instructor to be compared with</param> 
        /// <returns>Result of customly implemented Equals method</returns> 
        public override bool Equals(object mObject)
        {
            Player mod = mObject as Player;
            return this.Equals(mod);
        }


        /// <summary> 
        /// Equality check method for two instructors 
        /// </summary> 
        /// <param name="mod">Object of instructor to be matched with</param> 
        /// <returns>True if instructor surname, instructor name 
        /// matches instructor surname, instructor name of other instructor</returns> 
        public bool Equals(Player mod)
        {
            return (mod.PlayerSurname == PlayerSurname) &&
                   (mod.PlayerName == PlayerName) &&
                   (mod.TeamName == TeamName);// &&
                   //(mod.Goals == Goals);
        }

        /// <summary> 
        /// Reccommended method to override: GetHashCode 
        /// </summary> 
        /// <returns>Hash code for instructor surname,  
        /// instructor name (BITWISE XOR)</returns> 
        public override int GetHashCode()
        {
            return PlayerSurname.GetHashCode() ^
                   PlayerName.GetHashCode() ^
                   TeamName.GetHashCode();// ^
                   //Goals.GetHashCode();
        }

        /// <summary> 
        /// Formats header for instructor data type 
        /// </summary> 
        /// <returns> surname of instructor, name of instructor 
        /// wrapped in table format</returns> 
        public static string Header()
        {
            string line = System.Environment.NewLine +
                           "-----------------------------------------" + Environment.NewLine;
            line += "|  Player surname | Player name | Team name        |" + Environment.NewLine;
            line += "-----------------------------------------" + Environment.NewLine;
            return line;
        }

        /// <summary> 
        /// Formats footer for instructor data type 
        /// </summary> 
        /// <returns>Dashed line, adapted to table format</returns> 
        public static string Footer()
        {
            string line = "-----------------------------------------" + Environment.NewLine;
            return line;
        }

        /// <summary> 
        ///  Method for creating a string output from class properties (data fields) 
        /// </summary> 
        ///<returns> surname of instructor, name of instructor</returns> 
        public override string ToString()
        {
            return string.Format("| {0,-15} | {1,-11} | {2,-16} |",
                           PlayerSurname, PlayerName, TeamName);//, Goals);
        }
    }
}
