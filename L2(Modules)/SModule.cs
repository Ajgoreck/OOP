using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L2_Modules_
{
    internal class SModule
    {
        private string module;
        private string Tnames;
        private int credits;
        private string Snames;
        private string group;
        public SModule(string module, string tnames, int credits, string snames, string group)
        {
            this.module = module;
            Tnames = tnames;
            this.credits = credits;
            Snames = snames;
            this.group = group;
        }
        /// <summary>
        /// Returns the name of the module
        /// </summary>
        /// <returns></returns>
        public string GetModule() { return module; }
        /// <summary>
        /// Returns the name and surname of the teacher
        /// </summary>
        /// <returns></returns>
        public string GetTname() { return Tnames; }
        /// <summary>
        /// Returns the number of credits
        /// </summary>
        /// <returns></returns>
        public int GetCredits() { return credits; }
        /// <summary>
        /// Returns the name and surname of the student
        /// </summary>
        /// <returns></returns>
        public string GetSname() { return Snames; }
        /// <summary>
        /// Returns the name of the group
        /// </summary>
        /// <returns></returns>
        public string GetGroup() { return group; }
        /// <summary>
        /// Overloaded comparison operator
        /// </summary>
        /// <param name="module1">first module</param>
        /// <param name="module2">second module</param>
        /// <returns></returns>
        public static bool operator >(SModule module1, SModule module2)
        {
            // Compare by credits first
            if (module1.GetCredits() > module2.GetCredits())
            {
                return true;
            }
            // If credits are the same, compare by module name
            else if (module1.GetCredits() == module2.GetCredits())
            {
                return string.Compare(module1.GetModule(), module2.GetModule()) > 0;
            }
            return false;
        }
        /// <summary>
        /// Overloaded comparison operator
        /// </summary>
        /// <param name="module1">first module</param>
        /// <param name="module2">second module</param>
        /// <returns></returns>
        public static bool operator <(SModule module1, SModule module2)
        {
            // Compare by credits first
            if (module1.GetCredits() < module2.GetCredits())
            {
                return true;
            }
            // If credits are the same, compare by module name
            else if (module1.GetCredits() == module2.GetCredits())
            {
                return string.Compare(module1.GetModule(), module2.GetModule()) < 0;
            }
            return false;
        }
        /// <summary>
        /// Overridden method of Object class
        /// </summary>
        /// <param name="obj">object</param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            SModule other = (SModule)obj;
            return module == other.module && Tnames == other.Tnames && credits == other.credits &&
                   Snames == other.Snames && group == other.group;
        }
    }
}
