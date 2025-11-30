using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L1_Fotball
{
    /// <summary>
    /// Container class to store array of players
    /// Size of the container is changed dynamically.
    /// </summary>
    internal class ArrayOfPlayers
    {
        private Player[] Players; // Player data (array)
        public int Count { get; private set; } // Container size
        private int Capacity; // Container capacity

        /// <summary>
        /// Constructor (default capacity is 16)
        /// </summary>
        /// <param name="capacity">capacity of the conteiner</param>
        public ArrayOfPlayers(int capacity = 16)
        {
            this.Capacity = capacity;
            this.Players = new Player[capacity];
        }

        /// <summary>
        /// Creates a copy of players data (copy constructor)
        /// </summary>
        /// <param name="copy">Object from which data is copied</param>
        public ArrayOfPlayers(ArrayOfPlayers copy) : this(copy.Count) //call another constructor
        {
            for (int i = 0; i < copy.Count; i++)
            {
                Player s = copy.Get(i);
                this.Add(new Player(s)); // Calls copy constructor of Student
            }
        }

        /// <summary>
        /// Copies container elements (from left to right) if minimumCapacity > Capacity
        /// </summary>
        /// <param name="minimumCapacity">Minimum capacity of container</param>
        private void EnsureCapacity(int minimumCapacity)
        {
            if (minimumCapacity > this.Capacity)
            {
                Player[] temp = new Player[minimumCapacity];
                for (int i = 0; i < this.Count; i++)
                {
                    temp[i] = this.Players[i];
                }
                this.Capacity = minimumCapacity;
                this.Players = temp;
            }
        }

        /// <summary>
        /// Add element to the end of container
        /// </summary>
        /// <param name="player">Element to be added</param>
        public void Add(Player player)
        {
            if (this.Count == this.Capacity) //container is full
            {
                EnsureCapacity(this.Capacity * 2);
            }
            this.Players[this.Count++] = player;
        }

        /// <summary>
        /// Gets element from container by index
        /// </summary>
        /// <param name="index">Element location (position) in container</param>
        /// <returns>Players object</returns>
        public Player Get(int index)
        {
            return this.Players[index];
        }

        /// <summary>
        /// Removes element from container by index ( 0 <= index <= count)
        /// </summary>
        /// <param name="index">Element's index</param>
        public void RemoveAt(int index)
        {
            if (index >= 0 && index <= this.Count)
            {
                for (int i = index; i < this.Count - 1; i++)
                    Players[i] = Players[i + 1];
                this.Count = this.Count - 1;
            }
        }

        /// <summary>
        ///  Removes element from container by value
        /// </summary>
        /// <param name="s">Element which we want to remove</param>
        public void Remove(Player s)
        {
            for (int i = 0; i < this.Count; i++)
            {
                if (Players[i].Equals(s))
                {
                    this.RemoveAt(i);
                }
            }
        }

        /// <summary>
        /// Method for inserting data
        /// </summary>
        /// <param name="index">Element;s index</param>
        /// <param name="s">Element which we want to insert</param>
        public void Insert(int index, Player s)
        {
            // check for index out of bounds error
            if (index >= 0 && index <= this.Count)
            {
                if (this.Count == this.Capacity) //container is full
                {
                    EnsureCapacity(this.Capacity * 2);
                }
                // Insert element
                for (int i = this.Count; i > index; i--)
                    Players[i] = Players[i - 1];
                Players[index] = s;
                this.Count = this.Count + 1;
            }
        }

        /// <summary>
        /// Search of location for element to be inserted in sorted container
        /// </summary>
        /// <param name="newplayer">The player to be inserted</param>
        /// <returns></returns>
        public int InsertLocationInSorted(Player newplayer)
        {
            int i;
            for (i = 0; (i < Count) && Players[i].CompareTo(newplayer) > 0; i++)
            {
            }
            return i;
        }

        /// <summary>
        /// Search of location for element to be inserted in sorted container
        /// </summary>
        /// <param name="player">The player to be inserted</param>
        /// <returns></returns>
        public int FindIndex(Player player)
        {
            int index = 0;
            while (index < Count && player.CompareTo(Get(index)) < 0)
            {
                index++;
            }
            return index;
        }



        /// <summary>
        /// Search for element student in container
        /// </summary>
        /// <param name="student">Element that is searched</param>
        /// <returns>True if student is found in container (false otherwise)</returns>
        public bool Contains(Player student)
        {
            for (int i = 0; i < this.Count; i++)
            {
                if (this.Players[i].Equals(student))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Buble sort method
        /// </summary>
        public void Sort()
        {
            bool flag = true;
            while (flag)
            {
                flag = false;
                for (int i = 0; i < this.Count - 1; i++)
                {
                    Player a = this.Players[i];
                    Player b = this.Players[i + 1];
                    if (a.CompareTo(b) < 0)
                    {
                        this.Players[i] = b;
                        this.Players[i + 1] = a;
                        flag = true;
                    }
                }
            }
        }
    }
}
    
