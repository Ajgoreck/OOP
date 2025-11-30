using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_Holdanskyi
{
    // Static class for handling calculations (5 tasks)
    static class TaskUtils
    {

        /// <summary>
        /// Task1: Finds football team whose players scored the most goals
        /// </summary>
        /// <param name="Data">Associative container of initial data</param>
        /// <returns>Name of the team which scores more goals</returns>
        public static string TeamWithMoreGoals(Dictionary<string, MyLinkedList> Data)
        {
            string t = "";
            int goals = 0;
            int sum;
            foreach (KeyValuePair<string, MyLinkedList> pair in Data)
            {
                sum = 0;
                string team=pair.Key;
                for (pair.Value.Start(); pair.Value.Exists(); pair.Value.Next() ) 
                {
                    Player p = pair.Value.GetData();
                    sum += p.Goals;
                }
                if (sum > goals)
                {
                    t=team;
                    goals = sum;
                }
            }
            return $"{t} scored more goals - {goals}";
        }

        /// <summary>
        /// Task2: Create a container of players from all teams whose scored goals is in range
        ///  [v-a; v+b] where v is the averag of scored goals
        /// </summary>
        /// <param name="Data">Initional Data of two teams</param>
        /// <param name="a">value is entered from keyboard</param>
        /// <param name="b">value is entered from keyboard</param>
        /// <returns>New linked list fulfils the conditions </returns>
        public static MyLinkedList GoalsInRange(Dictionary<string, MyLinkedList> Data, int a, int b)
        {
            MyLinkedList P = new MyLinkedList();
            MyLinkedList temp = new MyLinkedList();
            double avg;
            foreach (KeyValuePair<string, MyLinkedList> pair in Data)
            {
                string team = pair.Key;
                avg = pair.Value.Average();
                for (pair.Value.Start(); pair.Value.Exists(); pair.Value.Next())
                {
                    Player p = pair.Value.GetData();
                    if (p.Goals >= avg - a && p.Goals <= avg + b)
                    {
                        P.AddToEnd(p);
                    }
                }
                //if (!NewContainer.ContainsKey(team))
                //{
                //    NewContainer.Add(team, P);
                //}
                //P.Destroy();
            }
            return P;
        }

        /// <summary>
        /// Task5: Insert data to result container of new players who scored more goals than G
        /// </summary>
        /// <param name="Insertion">Container of new players</param>
        /// <param name="Results">Result conatainer</param>
        /// <param name="g">value is entered from keyboard</param>
        public static void Insert(Dictionary <string, MyLinkedList> Insertion, ref MyLinkedList Results, int g)
        {
            foreach (KeyValuePair<string, MyLinkedList> pair in Insertion)
            {
                Results.Insert(pair.Value,g);
            }
        }
    }
}
