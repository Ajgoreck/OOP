using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P5_Ihor
{

        /// Data class for storing single entry of selected module
        /// Implemented interfaces: IComparable, IEquatable
        /// </summary>
        public class SelectedModule : IComparable<SelectedModule>, IEquatable<SelectedModule>
        {
            // Auto-properties
            public int ID { get; set; }
            public string NameOfModule { get; set; }
            public string StudentName { get; set; }
            public string StudentSurname { get; set; }
            public string Group { get; set; }
            /// <summary>
            /// Default constructor
            /// </summary>
            public SelectedModule()
            {
            }
            /// <summary>
            /// Constructor with parameters
            /// </summary>
            /// <param name="ID">New value of student ID</param>
            /// <param name="NameOfModule">New value of module name</param>
            /// <param name="StudentName">New value of student name</param>
            /// <param name="StudentSurname">New value of student surname</param>
            /// <param name="Group">New value of student group</param>
            public SelectedModule(int ID, string NameOfModule, string StudentSurname,
            string StudentName, string Group)
            {
                this.ID = ID;
                this.NameOfModule = NameOfModule;
                this.StudentSurname = StudentSurname;
                this.StudentName = StudentName;
                this.Group = Group;
            }
            /// <summary>
            /// Formats header for selected modules by student data type
            /// </summary>
            /// <returns>id, name of module, surname of student, name of student and group
            /// wrapped in table format</returns>
            public static string Header()
            {
                string line = System.Environment.NewLine +
                "--------------------------------------------------------------------" +
                Environment.NewLine;
                line += "| ID | Module | Student surname | Student name | Group |" +
                Environment.NewLine;
                line += "--------------------------------------------------------------------" +
                Environment.NewLine;
                return line;
            }
            /// <summary>
            /// Formats footer for selected modules by student
            /// </summary>
            /// <returns>Dashed line, adapted to table format</returns>
            public static string Footer()
            {
                string line = "--------------------------------------------------------------------" +
                Environment.NewLine;
                return line;
            }
            /// <summary>
            /// Method for creating a string output from class properties (data fields)
            /// </summary>
            ///<returns> 5 data fields: id, name of module, surname of student,
            /// name of student and group concatenated to single string<returns>
            public override string ToString()
            {
                return string.Format("| {0,2:d} | {1,-12} | {2,10} | {3,10} | {4,5} |",
                ID, NameOfModule, StudentSurname, StudentName, Group);
            }
            /// <summary>
            /// Comparer: by surname and name of student
            /// </summary>
            /// <param name="other"></param>
            /// <returns>1 if surname is greater than surname of other
            /// or if both surnames are equal and name is less than name of other
            /// -1 if surname is less than surname of other
            /// or if both surnames are equal and name is greater than name of other
            /// 0 is returned otherwise
            /// </returns>
            public int CompareTo(SelectedModule other)
            {
                int ip1 = String.Compare(StudentSurname, other.StudentSurname,
               StringComparison.CurrentCulture);
                int ip2 = String.Compare(StudentName, other.StudentName,
                StringComparison.CurrentCulture);
                if (ip1 > 0 || (ip1 == 0 && ip2 < 0))
                    return 1;
                else if (ip1 < 0 || (ip1 == 0 && ip2 > 0))
                    return -1;
                return 0;
            }
            /// <summary>
            /// Equality check method for two selected modules (overriden from Object class)
            /// </summary>
            /// <param name="mObject">Other selected modules to be compared with</param>
            /// <returns>Result of customly implemented Equals method</returns>
            public override bool Equals(object mObject)
            {
                SelectedModule mod = mObject as SelectedModule;
                return this.Equals(mod);
            }
            /// <summary>
            /// Equality check method for two selected modules
            /// </summary>
            /// <param name="mod">Object of selected module to be matched with</param>
            /// <returns>True if id, name of module, student surname, student name and group
            /// matches id, name of module, student surname, student name and group of other
            /// selected module</returns>
            public bool Equals(SelectedModule mod)
            {
                return (mod.ID == ID) &&
                (mod.NameOfModule == NameOfModule) &&
               (mod.StudentName == StudentName &&
               (mod.StudentSurname == StudentSurname &&
               (mod.Group == Group)));
            }

            /// <summary>
            /// Reccommended method to override: GetHashCode
            /// </summary>
            /// <returns>id, name of module, student surname,
            /// student name and group (BITWISE XOR)</returns>
            public override int GetHashCode()
            {
                return ID.GetHashCode() ^
                NameOfModule.GetHashCode() ^
               StudentName.GetHashCode() ^
               StudentSurname.GetHashCode() ^
               Group.GetHashCode();
            }
        }
}
