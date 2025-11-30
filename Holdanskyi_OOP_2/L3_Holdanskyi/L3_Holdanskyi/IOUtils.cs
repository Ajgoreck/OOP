using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_Holdanskyi
{
    // Static class for handling I/O file operations (reading, writing)
    static class IOUtils
    {
        //  Reads initial data from folder
        // Key: Owner name
        // Value:data of electronic devices
        public static Dictionary<string, MyLinkedList> Read(string folderPath)
        {
            // Associative container to store initial data
            Dictionary<string, MyLinkedList> Data =
            new Dictionary<string, MyLinkedList>();
            // Get Path for selected directory
            DirectoryInfo selectedFolder = new DirectoryInfo(folderPath);
            // Scan files in selected folder
            foreach (FileInfo file in selectedFolder.GetFiles())
            {
                // Returns file path as a string
                string fileName = file.ToString();
                string fullName = file.FullName;
                // Check for .txt files
                // Extract extension for file
                string extension = fileName.Substring(fileName.IndexOf("."));
                extension = extension.ToLower();
                if (extension.Equals(".txt"))
                {
                    // Avoid program crash if selected folder is inappropriate
                    try
                    {
                        // Process each text file
                        using (StreamReader reader = new StreamReader(fullName))
                        {
                            string[] Header = reader.ReadLine().Split(';');
                            string TeamName = Header[0];
                            string mLine;
                            MyLinkedList Players = new MyLinkedList();
                            while ((mLine = reader.ReadLine()) != null)
                            {
                                string[] parts = mLine.Split(',');
                                string Surname = parts[0].Trim();
                                string Name = parts[1].Trim();
                                int number = Convert.ToInt32(parts[2]);
                                Position position;
                                Enum.TryParse(parts[3], out position);
                                int Goals = Convert.ToInt32(parts[4]);
                                Player P =
                                new Player(Surname, Name, number, position, Goals);
                                // Avoid duplicates
                                if (!Players.Contains(P))
                                    Players.AddToEnd(P);
                            }
                            // Add read contents to dictionary
                            // Key: name of owner
                            // Value: data of electronic devices
                            // Avoid possible key duplicates
                            if (!Data.ContainsKey(TeamName))
                            {
                                Data.Add(TeamName, Players);
                            }
                        }
                    }
                    catch (Exception)
                    {
                        throw; // Rethrow exception (handled in method call)
                    }
                }
            }
            return Data;
        }

        // Read data of electronic devices for insertion
        public static Dictionary<string, MyLinkedList> ReadForInsertion(string Path)
        {
            Dictionary<string, MyLinkedList> Insertion = new Dictionary<string, MyLinkedList>();
            try
            {
                using (StreamReader reader = new StreamReader(Path))
                {
                    string[] Header = reader.ReadLine().Split(';');
                    string TeamName = Header[0];
                    string mLine;
                    MyLinkedList Players = new MyLinkedList();
                    while ((mLine = reader.ReadLine()) != null)
                    {
                        string[] parts = mLine.Split(',');
                        string Surname = parts[0].Trim();
                        string Name = parts[1].Trim();
                        int number = Convert.ToInt32(parts[2]);
                        Position position;
                        Enum.TryParse(parts[3], out position);
                        int Goals = Convert.ToInt32(parts[4]);
                        Player P =
                        new Player(Surname, Name, number, position, Goals);
                        // Avoid duplicates
                        if (!Players.Contains(P))
                            // ElectronicDevices.AddToFront(ED);
                            Players.AddToEnd(P);
                    }
                    if (!Insertion.ContainsKey(TeamName))
                    {
                        Insertion.Add(TeamName, Players);
                    }
                }
            }
            catch (Exception)
            {
                throw; // Rethrow exception (handled in method call)
            }
            return Insertion;
        }
    }
}
