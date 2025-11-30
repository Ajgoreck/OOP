//Text file L3_10T.txt contains text. The delimiters are known.
//Text in each line is read from left to right.
//Move each token (word), which have at least one character from the longest token of the line, except the longest token the end of the line with delimiters after them.
//Write modified text to a separate result file Results.txt. Prepare analysis file Analysis.txt using table format (2 columns): line number, longest word. 
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace L3
{
    internal class Program
    {
        static void Main()
        {
            string inputFile = "L3_10T.txt";
            string resultFile = "Results.txt";
            string analysisFile = "Analysis.txt";
            ProcessFile(inputFile, resultFile, analysisFile);
        }

        /// <summary>
        /// Write results and analysis
        /// </summary>
        /// <param name="inputFile">File with initial text</param>
        /// <param name="resultFile">Results file</param>
        /// <param name="analysisFile">Analysis file</param>
        static void ProcessFile(string inputFile, string resultFile, string analysisFile)
        {
            using (var reader = new StreamReader(inputFile))
            using (var writer = new StreamWriter(resultFile))
            using (var analysisWriter = new StreamWriter(analysisFile))
            {
                int lineNumber = 0;
                analysisWriter.WriteLine("Line number  |  Longest word");
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    lineNumber++;

                    string longestWord = ProcessLine(line, writer);
                    writer.WriteLine();
                    // Write analysis to the analysis file
                    analysisWriter.Write(lineNumber);
                    analysisWriter.Write("  |  ");
                    analysisWriter.WriteLine(longestWord);
                }
            }
        }

        /// <summary>
        /// Move each token (word), which have at least one character from the longest token of the line, except the longest
        /// token the end of the line
        /// </summary>
        /// <param name="line">The longest token of the line</param>
        /// <param name="writer"></param>
        /// <returns></returns>
        static string ProcessLine(string line, StreamWriter writer)
        {
            string[] tokens = line.Split(' ');
            string longestWord = FindLongestWord(tokens);

            // Use StringBuilder to build the modified line
            StringBuilder modifiedLine = new StringBuilder();

            foreach (string token in tokens)
            {
                if ((token.Length > 0 && !ContainsAnyCharacterFrom(token, longestWord)) || token.Length == longestWord.Length)
                {
                    modifiedLine.Append(token + ' ');
                }
            }

            // Move the words with at least one character from the longest word to the end with delimiters after them
            foreach (string token in tokens)
            {
                if (token.Length > 0 && token != longestWord && ContainsAnyCharacterFrom(token, longestWord))
                {
                    modifiedLine.Append(token + ' ');
                }
            }

            // Write the entire modified line to the StreamWriter
            writer.WriteLine(modifiedLine.ToString().Trim());

            return longestWord;
        }


        /// <summary>
        /// Determines if a word contains any characters from another word
        /// </summary>
        /// <param name="source">A word that checks for character content </param>
        /// <param name="characters">Given word with the characters</param>
        /// <returns></returns>
        static bool ContainsAnyCharacterFrom(string source, string characters)
        {
            foreach (char c in characters)
            {
                if (source.Contains(c))
                {
                    return true;
                }
            }
            return false;
        }
        /// <summary>
        /// Finding the longest word in the array of words
        /// </summary>
        /// <param name="words">array of words</param>
        /// <returns></returns>
        static string FindLongestWord(string[] words)
        {
            string longestWord = "";

            foreach (string word in words)
            {
                if (word.Length > longestWord.Length)
                {
                    longestWord = word;
                }
            }
            return longestWord;
        }
    }
}
