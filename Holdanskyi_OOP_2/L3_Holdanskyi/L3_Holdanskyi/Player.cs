using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_Holdanskyi
{
    public enum Position
    {
        defender,
        midfielder,
        forward
    }

    // Data class for storing single player
    public class Player
    {
        //Auto-Properties
        public string Surname { get; set; }
        public string Name { get; set; }
        public int Number { get; set; }
        public Position Position { get; set; }
        public int Goals { get; set; }

        /// <summary>
        /// Default constructor (no parameters)
        /// </summary>
        public Player() { }

        /// <summary>
        /// Constructor (with defolt values)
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
        /// Method for creating a string output from class properties (data fields)
        /// </summary>
        /// <returns>Surname, Name, Number, Position, Goals to single string</returns>
        public override string ToString()
        {
            return string.Format("{0,-11} | {1,-12:d} | {2,-7:d} | {3,-12:d} | {4,-7:d} ",
                Surname, Name, Number, Position.ToString(), Goals);
        }

        /// <summary>
        /// Overridden method Equals(), check object equality
        /// </summary>
        /// <param name="myObject">Our object</param>
        /// <returns></returns>
        public override bool Equals(object myObject)
        {
            Player p = myObject as Player;
            return p.Surname == Surname && 
            p.Name == Name &&
            p.Number == Number &&
            p.Position == Position &&
            p.Goals == Goals;
        }

        /// <summary>
        /// Reccommended method to override: GetHashCode
        /// </summary>
        /// <returns>Hash code for Surname, Name, Number, Position, Goals</returns>
        public override int GetHashCode()
        {
            return Surname.GetHashCode() ^
            Name.GetHashCode() ^
            Number.GetHashCode() ^
            Position.GetHashCode() ^
            Goals.GetHashCode();
        }

        // Overloaded operator >=(by surname, name and shirt number)
        public static bool operator >=(Player first, Player second)
        {
            int poz1 = String.Compare(first.Surname, second.Surname, StringComparison.CurrentCulture);
            int poz2 = String.Compare(first.Name, second.Name, StringComparison.CurrentCulture);
            return poz1 < 0 || 
                poz1==0 && poz2 < 0 ||
                poz1 == 0 && poz2 == 0 && first.Number>second.Number;
        }
        // Overloaded operator <=(by surname, name alphabetically and shirt number)
        public static bool operator <=(Player first, Player second)
        {
            int poz1 = String.Compare(first.Surname, second.Surname, StringComparison.CurrentCulture);
            int poz2 = String.Compare(first.Name, second.Name, StringComparison.CurrentCulture);
            return poz1 > 0 ||
                poz1 == 0 && poz2 > 0 ||
                poz1 == 0 && poz2 == 0 && first.Number < second.Number;
        }
    }
}
