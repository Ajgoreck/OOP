using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace L1_Fotball
{
    public enum Position
    {
        defender,
        midfielder,
        forward
    }
    /// <summary>
    /// Class to store data for single team
    /// </summary>
    internal class Player
    {
        //Auto-Properties
        public string Surname { get; set; }
        public string Name { get; set; }
        public int Number {  get; set; }
        public Position Position { get; set; }
        //public string Position { get; set; }
        public int Goals { get; set; }

        /// <summary>
        /// Default constructor
        /// </summary>
        public Player() { }
        /// <summary>
        /// Copy constructor
        /// </summary>
        /// <param name="S">Data of Team object to be copied from</param>
        public Player(Player S)
        {
            this.Surname = S.Surname;
            this.Name = S.Name;
            this.Number = S.Number; 
            this.Position = S.Position;
            this.Goals = S.Goals;
        }
        /// <summary>
        /// Constructor with parametrs
        /// </summary>
        /// <param name="Name">Player name</param>
        /// <param name="Surname">Player surname</param>
        /// <param name="Number">Shirt number</param>
        /// <param name="Position">Player's position</param>
        /// <param name="Goals">Goals in season</param>
        public Player(string Surname, string Name, int Number, Position Position, int Goals)
        {
            this.Surname = Surname;
            this.Name = Name;
            this.Number = Number;
            this.Position = Position;
            this.Goals = Goals;
        }
        /// <summary>
        /// Overridden method Equals(), check object equality
        /// </summary>
        /// <param name="myObject">Our object</param>
        /// <returns></returns>
        public override bool Equals(object myObject)
        {
            Player stud = myObject as Player;
            return stud.Surname == Surname;
        }
        /// <summary>
        /// Player comparison method (comparer)
        /// </summary>
        /// <param name="other">Another player to be compared with</param>
        /// <returns></returns>
        public int CompareTo(Player other)
        {
            if (this.Surname.CompareTo(other.Surname) < 0) return 1;
            else if (this.Surname.CompareTo (other.Surname) > 0) return -1;
            if (this.Name.CompareTo(other.Name) < 0) return 1;
            else if (this.Name.CompareTo(other.Name) > 0) return -1;
            if (this.Number > other.Number) return 1;
            else if (this.Number < other.Number) return -1;
            return 0;
        }

        /// <summary>
        /// Method for creating a string output from class properties (data fields)
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return string.Format("{0,-2:d} {1,-12:d} {2,-7:d} {3,-12:d} {4,-7:d} ",
                Surname, Name, Number, Position.ToString(), Goals);
        }
    }
}
