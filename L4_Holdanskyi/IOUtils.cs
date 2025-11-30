using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace P5
{
    internal class IOUtils
    {
        /// <summary> 
        /// Reads initial data of selected modules by students from filename 
        /// </summary> 
        /// <param name="filename">Path to filename</param> 
        /// <returns>A doubly linked list of selected modules by students </returns> 
        public static GenericDoublyLinkedList<Player> ReadPlayers(string filename)
        {
            GenericDoublyLinkedList<Player> players =
                           new GenericDoublyLinkedList<Player>();
            string line = null;
            try
            {
                using (StreamReader reader = new StreamReader(filename, Encoding.UTF8))
                {
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = line.Split(',');
                        string playerSurname = parts[0];
                        string playerName = parts[1];
                        string teamName = parts[2];
                        // Create object 
                        Player sm = new Player(playerSurname, playerName, teamName);
                        // Avoid duplicates 
                        if (!players.Contains(sm))
                            players.AddToEnd(sm);
                    }
                }

            }
            catch (Exception)
            {
                throw; // Rethrow exception (handled in method call) 
            }
            return players;
        }

        /// <summary> 
        /// Reads initial data of modules filename 
        /// </summary> 
        /// <param name="filename">Path to filename</param> 
        /// <returns>A doubly linked list of modules </returns> 
        public static GenericDoublyLinkedList<Oficial> ReadOficial(string filename)
        {
            GenericDoublyLinkedList<Oficial> modules =
                        new GenericDoublyLinkedList<Oficial>();
            string line = null;
            try
            {
                using (StreamReader reader = new StreamReader(filename, Encoding.UTF8))
                {
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = line.Split(',');
                        string playerSurname = parts[0];
                        string playerName = parts[1];
                        int goals = int.Parse(parts[2]);
                        Oficial o = new Oficial(playerSurname, playerName, goals);
                        // Avoid duplicates 
                        if (!modules.Contains(o))
                            modules.AddToEnd(o);
                    }
                }
            }
            catch (Exception)
            {
                throw;     // Rethrow exception (handled in method call) 
            }
            return modules;
        }
    }
}

