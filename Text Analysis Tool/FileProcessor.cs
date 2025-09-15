using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Text_Analysis_Tool
{
    internal class FileProcessor
    {
        static string[] linesInFile;

        // Reads the words from a text file and adds them to the WordTree with the line numbers where they appear
        public static void readFileWords(string fileName)
        {
            WordTree wordTree = new WordTree();
            linesInFile = File.ReadAllLines(fileName);
            int lineNumber = 0;
            int numberWords = 0;
            //delimiters are chars that split words in a text file
            char[] delimiters = { ' ', ',', '"', ':', ';', '?', '!', '-', '.', '\'', '*' };
            foreach (string line in linesInFile) 
            {
                lineNumber++; 
                              
                string[] wordsInLine = line.Split(delimiters, System.StringSplitOptions.RemoveEmptyEntries);
                foreach (string word in wordsInLine)
                {
                    if (isWord(word))
                    {
                        numberWords++;
                        wordTree.AddWord(word.ToLower(), lineNumber);
                    }
                }
            }
        }

        static Boolean isWord(string str)
        {
            return Regex.IsMatch(str, @"\b(?:[a-z]{2,}|[ai])\b", RegexOptions.IgnoreCase);
        }
    }
}

