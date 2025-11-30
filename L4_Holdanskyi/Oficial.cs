using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P5
{
    /// <summary> 
    /// Data class for storing single oficial information  
    /// Implemented interfaces: IComparable, IEquatable 
    /// </summary> 
    public class Oficial : IComparable<Oficial>, IEquatable<Oficial>
    {
        // Auto-properties  
        public string PlayerSurname { get; set; }
        public string PlayerName { get; set; }
        public int Goals { get; set; }

        //!!! Derived property (inner mechanic): how many students selected a module 
        public int NumOfPlayerSelected { get; set; }

        /// <summary> 
        /// Default constructor 
        /// </summary> 
        public Oficial()
        {

        }

        /// <summary> 
        /// Constructor with parameters  
        /// </summary> 
        /// <param name="moduleName">New value for module name</param> 
        /// <param name="instructorSurname">New value for surname of instructor</param> 
        /// <param name="instructorName">New value for name of instructor</param> 
        /// <param name="Credits">New value for credits</param> 
        public Oficial(string playerSurname, string playerName, int goals)
        {
            this.PlayerSurname = playerSurname;
            this.PlayerName = playerName;
            this.Goals = goals;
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
        public int CompareTo(Oficial other)
        {
            int ip1 = String.Compare(PlayerSurname, other.PlayerSurname,
                                     StringComparison.CurrentCulture);
            int ip2 = String.Compare(PlayerName, other.PlayerName,
                                     StringComparison.CurrentCulture);
            if (ip1 > 0 || (ip1 == 0 && ip2 < 0))
                return 1;
            else if (ip1 < 0 || (ip1 == 0 && ip2 > 0))
                return -1;
            return 0;
        }
        /// <summary> 
        /// Equality check method for two modules (overriden from Object class) 
        /// </summary> 
        /// <param name="mObject">Other module to be compared with</param> 
        /// <returns>Result of customly implemented Equals method</returns> 
        public override bool Equals(object mObject)
        {
            Oficial mod = mObject as Oficial;
            return this.Equals(mod);
        }
        /// <summary> 
        /// Equality check method for two modules 
        /// </summary> 
        /// <param name="mod">Object of module to be matched with</param> 
        /// <returns>True if instructor surname, instructor name and module name 
        /// match instructor surname, instructor name and module name of other module</returns> 
        public bool Equals(Oficial mod)
        {
            return (mod.PlayerSurname == PlayerSurname) &&
                   (mod.PlayerName == PlayerName &&
                   (mod.Goals == Goals));
        }
        /// <summary> 
        /// Reccommended method to override: GetHashCode 
        /// </summary> 
        /// <returns>Hash code for instructor surname,  
        /// instructor name and module name (BITWISE XOR)</returns> 
        public override int GetHashCode()
        {
            return PlayerSurname.GetHashCode() ^ PlayerName.GetHashCode() ^
                   Goals.GetHashCode();
        }
        /// <summary> 
        /// Formats header for module data type 
        /// </summary> 
        /// <returns>Name of module, surname of instructor, name of instructor and credits 
        /// wrapped in table format</returns> 
        public static string Header()
        {
            string line = System.Environment.NewLine +
                           "------------------------------------------------------------------" +
                           Environment.NewLine;
            line += "| Player surname | Player name    | Goals   |" +
                    Environment.NewLine;
            line += "------------------------------------------------------------------" +
                    Environment.NewLine;
            return line;
        }

        /// <summary> 
        /// Formats footer for module data type 
        /// </summary> 
        /// <returns>Dashed line, adapted to table format</returns> 
        public static string Footer()
        {
            string line = "------------------------------------------------------------------" +
                           Environment.NewLine;
            return line;
        }

        /// <summary> 
        ///  Method for creating a string output from class properties (data fields) 
        /// </summary> 
        ///<returns> 4 data fields: name of module, surname of instructor,  
        /// name of instructor and credits concatenated to single string</returns> 
        public override string ToString()
        {
            return string.Format("| {0,-14} |   {1,-10}   | {2,-7} |",
                                    PlayerSurname, PlayerName, Goals);
        }
    }
}

