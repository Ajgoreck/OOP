using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L2
{
    internal class SModules
    {
        const int Cn = 50;
        private SModule[] Modules;
        private int count;
        public SModules()
        {
            count = 0;
            Modules = new SModule[Cn];
        }
        /// <summary>
        /// Returns a specific module from the container
        /// </summary>
        /// <param name="i">index</param>
        /// <returns></returns>
        public SModule GetModule(int i) { return Modules[i]; }
        /// <summary>
        /// Returns count of modules 
        /// </summary>
        /// <returns></returns>
        public int GetCount() { return count; }
        /// <summary>
        /// Adding one more module to the container
        /// </summary>
        /// <param name="module"></param>
        public void AddModule(SModule module) { Modules[count++] = module; }
        //Sort this container by number of credits and name of module in ascending order.
        /// <summary>
        /// Sorts the modules in the collection by credits and module name. (bubble sort)
        /// </summary>
        public void SortMdsByCreditsAndModuleName()
        {
            bool changed = true;

            while (changed)
            {
                changed = false;

                for (int j = 0; j < count - 1; j++)
                {
                    SModule module1 = Modules[j];
                    SModule module2 = Modules[j + 1];

                    // Compare by credits first
                    if (module1.GetCredits() < module2.GetCredits() || (module1.GetCredits() == module2.GetCredits() && module1.GetModule().CompareTo(module2.GetModule()) < 0))
                    {
                        SwapModules(Modules, j, j + 1);
                        changed = true;

                    }
                }
            }
        }
        //Sort this container by number of credits and name of module in ascending order.
        /// <summary>
        /// Swaps two modules in the collection.
        /// </summary>
        /// <param name="modules">The array of modules.</param>
        /// <param name="index1">The index of the first module</param>
        /// <param name="index2">The index of the second module</param>
        private void SwapModules(SModule[] modules, int index1, int index2)
        {
            SModule temp = modules[index1];
            modules[index1] = modules[index2];
            modules[index2] = temp;
        }
    }
}
