using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L2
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

        }
}
