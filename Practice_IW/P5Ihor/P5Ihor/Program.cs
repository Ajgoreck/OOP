using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P5
{
    internal class Program
    {
        const string CFd = "TextFile.txt";
        const string CFr = "results.txt";
        const string CFa = "analysis.txt";

        static void Main(string[] args)
        {
            if (File.Exists(CFr)) File.Delete(CFr);
            //1
            //FindNumberOfLongestLine(CFd, CFr);
            //2
            //Process2(CFd, CFr, CFa);
            //3
            //Console.Write("Enter the word to remove: ");
            //string wordToRemove = Console.ReadLine();
            //Process3(CFd, CFr, wordToRemove);
            //4 
            int allPalindroms = 0;
            Process4(CFd, CFa, allPalindroms);
        }

        static void FindNumberOfLongestLine(string filename, string fvr)
        {
            int myLength = 0; // length of line 
            using (StreamReader reader = new StreamReader(filename, Encoding.GetEncoding(1257)))
            {
                using (StreamWriter fr = new StreamWriter(fvr, true))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (line.Length != myLength)
                        {
                            fr.WriteLine(line);
                        }
                    }
                }
            }
        }

        static bool WithoutComment(string line, out string modifiedLine)
        {
            modifiedLine = line;
            for (int i = 0; i < line.Length - 1; i++)
                if ((line[i] == '/' && line[i + 1] == '/') || (line[i] == '/' && line[i + 1] == '*' && line[i + 2] == ' ' && line[i + 3] == '*' && line[i + 4] == '/')) // check for single comment
                {
                    modifiedLine = line.Remove(i);
                    return true;
                }
            return false;
        }

        static void Process2(string fv, string fvr, string fa)
        {
            using (StreamReader reader = new StreamReader(fv, Encoding.UTF8))
            {
                // writing results to a seperate file (modified text)
                using (StreamWriter fr = new StreamWriter(fvr, false))
                {
                    // Writing results to analysis file
                    using (StreamWriter fra = new StreamWriter(fa, false))
                    {
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            if (line.Trim().Length > 0)
                            {
                                string modifiedLine = line;
                                if (WithoutComment(line, out modifiedLine))
                                    fra.WriteLine(line);
                                if (modifiedLine.Length > 0)
                                    fr.WriteLine(modifiedLine);
                            }
                            else
                                fr.WriteLine(line);
                        }
                    }
                }
            }
        }

        static void Process3(string fd, string fr, string wordToRemove)
        {
            using (StreamReader reader = new StreamReader(fd))
            {
                using (StreamWriter writer = new StreamWriter(fr))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string modifiedLine = RemoveWord(line, wordToRemove);
                        writer.WriteLine(modifiedLine);
                    }
                }
            }
        }

        static string RemoveWord(string line, string wordToRemove)
        {
            string lowerLine = line.ToLower();
            string lowerWord = wordToRemove.ToLower();

            StringBuilder modifiedLine = new StringBuilder();
            int index = 0;

            while (index < line.Length)
            {
                int wordIndex = lowerLine.IndexOf(lowerWord, index);
                if (wordIndex == -1)
                {
                    modifiedLine.Append(line.Substring(index));
                    break;
                }
                modifiedLine.Append(line.Substring(index, wordIndex - index));
                index = wordIndex + wordToRemove.Length;
                while (index < line.Length && !char.IsLetter(line[index]))
                {
                    modifiedLine.Append(line[index]);
                    index++;
                }
            }
            return modifiedLine.ToString();
        }

        static void Process4(string fd, string fa, int allpar)
        {
            using (StreamReader reader = new StreamReader(fd, Encoding.GetEncoding(1257)))
            {
                using (StreamWriter writer = new StreamWriter(fa, true))
                {
                    int i = 0;
                    string line;
                    writer.WriteLine("---------------------");
                    writer.WriteLine("|№| |NumOfPalindroms|");
                    writer.WriteLine("---------------------");
                    while ((line = reader.ReadLine()) != null)
                    {
                        writer.WriteLine("|{0}| |{1,8:d}       |", i + 1, Words(line, ref allpar));
                        i++;
                    }
                    writer.WriteLine("\nNumber of all palindroms: {0}", allpar);
                }
            }
        }
        static int Words(string myline, ref int allpar)
        {
            string[] words = myline.Split(' ', '.', ',', '!', '?', ':', ';', '(', ')', '\t');
            int match = 0;

            foreach (string word in words)
            {
                if (word.Length > 1 && char.ToLower(word[0]) == char.ToLower(word[word.Length - 1]))
                {
                    int i = 1;
                    while (i <= word.Length - i - 1) 
                    {
                        if (word[i] == word[word.Length - i - 1])
                        {
                            i++;
                            match++;
                        }
                        else
                        {
                            break;
                        }
                    }
                }

                if (word.Length == 1)
                {
                    match++;
                }
            }
            allpar += match;
            return match;
        }


    }
}