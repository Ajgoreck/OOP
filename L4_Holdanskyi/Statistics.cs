using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P5
{
    /// <summary>
    /// Class for storing statistic
    /// </summary>
    public class Statistics : IComparable<Statistics>, IEquatable<Statistics>
    {
        public string operation { get; set; }
        public int count { get; set; }

        /// <summary>
        /// Constructor for Statistics class.
        /// </summary>
        /// <param name="operation">The operation associated 
        /// with the statistics.</param>
        /// <param name="count">The count value for the 
        /// statistics.</param>
        public Statistics(string operation, int count)
        {
            this.operation = operation;
            this.count = count;
        }

        /// <summary>
        /// Default constructor for Statistics class.
        /// </summary>
        public Statistics()
        {

        }

        /// <summary>
        /// Compares the current Statistics object with 
        /// another Statistics object based on their count values.
        /// </summary>
        /// <param name="s">The Statistics object to compare with.</param>
        /// <returns>A value indicating the relative order of the objects.</returns>
        public int CompareTo(Statistics s)
        {
            return Convert.ToInt32(count > s.count);
        }

        /// <summary>
        /// Checks if the current Statistics object 
        /// is equal to another Statistics object.
        /// </summary>
        /// <param name="s">The Statistics object 
        /// to compare with.</param>
        /// <returns>True if the objects are equal,
        /// false otherwise.</returns>
        public bool Equals(Statistics s)
        {
            return operation == s.operation;
        }
    }
}
