using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P4IW
{
    internal class Faculty
    {
        const int Max = 100;
        private Student[] Students;
        private int n;
        public Faculty()
        {
            n = 0;
            Students = new Student[Max];
        }
        public int Get() { return n; }
        public Student Get(int i) { return Students[i]; }
        public void Add(Student st) { if (n < Max) Students[n++] = st; }
        public void GroupExists
            ...
        public void Sort()
        {
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (Students[j] <= Students[j + 1])
                    {
                        Student t = Students[j];
                        Students[j] = Students[j + 1];
                        Students[j + 1] = t;
                    }
                }
            }
        }
        public string FindMostPopularGroups()
        {

            Faculty groups = new Faculty();

            for (int j = 0; j < n; j++)
            {
                if (!groups.GroupExists(Students[j].GetGroup))
                {
                    Student g = new Student();
                    g.SetGroup(Students[j].GetGroup);
                    groups.Add(g);

                } else
                {
                    groups.GetGroupByName(Students[j].GetGroup).AddStudentNumber();
                }
            }


             /*
            string mostPopularGroups = "";
            int maxCount = 0;
            int numMostPopularGroups = 0;

            for (int i = 0; i < n; i++)
            {
                int count = 0;
                for (int j = 0; j < n; j++)
                {
                    Student student1 = Students[i];
                    Student student2 = Students[j];
                    if (Students[j].Equals(Students[i]))
                    {
                        count++;
                    }
                }

                if (count > maxCount)
                {
                    maxCount = count;
                    numMostPopularGroups = 1;
                    mostPopularGroups = Students[i].GetGroup();
                }
                else if (count == maxCount)
                {
                    if (numMostPopularGroups > 0)
                    {
                        mostPopularGroups += " "; // Add a space between group names
                    }
                    mostPopularGroups += Students[i].GetGroup();
                    numMostPopularGroups++;
                }
            }
            return mostPopularGroups;
             */
        }



    }
}
