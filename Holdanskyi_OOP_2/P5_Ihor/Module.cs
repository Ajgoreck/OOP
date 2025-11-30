using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P5_Ihor
{
    /// <summary>
    /// Data class for storing single module
    /// Implemented interfaces: IComparable, IEquatable
    /// </summary>
    public class Module : IComparable<Module>, IEquatable<Module>
    {
        // Auto-properties
        public string NameOfModule { get; set; }
        public string InstructorSurname { get; set; }
        public string InstructorName { get; set; }
        public int Credits { get; set; }
        //!!! Derived property (inner mechanic): how many students selected a module
        public int NumOfStudentsSelected { get; set; }
        /// <summary>
        /// Default constructor
        /// </summary>
        public Module()
        {
        }
        /// <summary>
        /// Constructor with parameters
        /// </summary>
        /// <param name="moduleName">New value for module name</param>
        /// <param name="instructorSurname">New value for surname of instructor</param>
        /// <param name="instructorName">New value for name of instructor</param>
        /// <param name="Credits">New value for credits</param>
        public Module(string moduleName, string instructorSurname, string instructorName,
        int Credits)
        {
            this.NameOfModule = moduleName;
            this.InstructorSurname = instructorSurname;
            this.InstructorName = instructorName;
            this.Credits = Credits;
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
        public int CompareTo(Module other)
        {
            int ip1 = String.Compare(InstructorSurname, other.InstructorSurname,
            StringComparison.CurrentCulture);
            int ip2 = String.Compare(InstructorName, other.InstructorName,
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
            Module mod = mObject as Module;
            return this.Equals(mod);
        }
        /// <summary>
        /// Equality check method for two modules
        /// </summary>
        /// <param name="mod">Object of module to be matched with</param>
        /// <returns>True if instructor surname, instructor name and module name
        /// match instructor surname, instructor name and module name of other module</returns>
        public bool Equals(Module mod)
        {
            return (mod.InstructorSurname == InstructorSurname) &&
            (mod.InstructorName == InstructorName &&
           (mod.NameOfModule == NameOfModule));
        }
        /// <summary>
        /// Reccommended method to override: GetHashCode
        /// </summary>
        /// <returns>Hash code for instructor surname,
        /// instructor name and module name (BITWISE XOR)</returns>
        public override int GetHashCode()
        {
            return InstructorSurname.GetHashCode() ^ InstructorName.GetHashCode() ^
            NameOfModule.GetHashCode();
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
            line += "| Module | Instructor surname | Instructor name | Credits |" +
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
        /// Method for creating a string output from class properties (data fields)
        /// </summary>
        ///<returns> 4 data fields: name of module, surname of instructor,
        /// name of instructor and credits concatenated to single string</returns>
        public override string ToString()
        {
            return string.Format("| {0,-12} | {1,-15} | {2,-15} | {3,-3:d} |",
            NameOfModule, InstructorSurname, InstructorName, Credits);
        }
    }
}
