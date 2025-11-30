using P5;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L4_Holdanskyi
{
    internal class TaskUtils
    {
        /// <summary>
        /// Compute average of all goals
        /// </summary>
        /// <param name="Oficials">Doubly linked list of oficial information</param>
        /// <returns></returns>
        private static double Average(GenericDoublyLinkedList<Oficial> Oficials)
        {
            double avg = 0;
            foreach (Oficial p in Oficials)
            {
                avg += p.Goals;
            }
            avg = avg / Oficials.Count;
            return avg;
        }

        /// <summary>
        /// Task1: Finds players who scored number of goals in define range
        /// </summary>
        /// <param name="Players">Doubly linked list of players</param>
        /// <param name="Oficials">Doubly linked list of oficial information</param>
        /// <param name="a">Given variable</param>
        /// <param name="b">Given variable</param>
        /// <returns></returns>
        public static GenericDoublyLinkedList<Team> GoalsInRange(GenericDoublyLinkedList<Player> Players, GenericDoublyLinkedList<Oficial> Oficials, int a, int b)
        {
            GenericDoublyLinkedList<Team> teams = new GenericDoublyLinkedList<Team>();
            double avg = Average(Oficials);
            foreach (Oficial p in Oficials)
            {
                if ((p.Goals >= avg - a) && (p.Goals <= avg + b))
                {
                    //string teamName, string playerSurname, string playerName, int goals
                    foreach (Player player in Players)
                    {
                        if (p.PlayerName == player.PlayerName && p.PlayerSurname == player.PlayerSurname)
                        {
                            Team t = new Team(player.TeamName, p.PlayerSurname, p.PlayerName, p.Goals);
                            if (!teams.Contains(t))
                            {
                                teams.AddToEnd(t);
                            }
                        }
                    }                    
                }
            }
            return teams;
        }

        /// <summary>
        /// Task2: Finds players from each team who scored the least number of goals
        /// </summary>
        /// <param name="Players">Doubly linked list of players</param>
        /// <param name="Oficials">Doubly linked list of oficial information</param>
        /// <returns></returns>
        public static GenericDoublyLinkedList<SinglePlayer> TheLeastGoals(GenericDoublyLinkedList<Player> Players, GenericDoublyLinkedList<Oficial> Oficials)
        {
            GenericDoublyLinkedList<SinglePlayer> players = new GenericDoublyLinkedList<SinglePlayer>();
            GenericDoublyLinkedList<Team> teams = new GenericDoublyLinkedList<Team>();
            int min = int.MaxValue;
            string temp = " ";
            foreach (Player player in Players)
            {
                foreach (Oficial p in Oficials)
                {
                    if (player.PlayerName == player.PlayerName && player.PlayerSurname == p.PlayerSurname)
                    {
                        Team t = new Team(player.TeamName, player.PlayerSurname, player.PlayerName, p.Goals);
                        teams.AddToEnd(t);
                    }

                }
            }
            foreach (Team t in teams)
            {
                min = int.MaxValue;
                temp = t.TeamName;
                foreach (Team team in teams)
                {
                    if (team.TeamName == temp && team.Goals <= min)
                    {
                        min = team.Goals;
                    }
                }
                foreach(Team team in teams)
                {
                    if(team.TeamName == temp && team.Goals == min)
                    {
                        SinglePlayer s = new SinglePlayer(team.PlayerSurname, team.PlayerName);
                        if (!players.Contains(s)) { players.AddToEnd(s); }
                    }
                }
            }           
            return players;          
        }

        /// <summary>
        /// Creates statistics counters for different operations.
        /// </summary>
        /// <param name="counter">The list of statistics counters.</param>
        public static void CreateStatistics(GenericDoublyLinkedList<Statistics> counter)
        {
            Statistics s1 = new Statistics("Players", 0);
            Statistics s3 = new Statistics("Characteristics", 0);
            Statistics s4 = new Statistics("Task1", 0);
            Statistics s5 = new Statistics("Task2", 0);



            counter.AddToEnd(s1);
            counter.AddToEnd(s3);
            counter.AddToEnd(s4);
            counter.AddToEnd(s5);
        }

        /// <summary>
        /// Updates the counter for a specific operation.
        /// </summary>
        /// <param name="counter">The list of statistics counters.</param>
        /// <param name="operation">The operation name.</param>
        public static void UpdateCounter(GenericDoublyLinkedList<Statistics> counter, string operation)
        {
            foreach (Statistics stat in counter)
            {
                if (stat.operation == operation)
                {
                    stat.count++;
                    break;
                }
            }
        }
    }
}
