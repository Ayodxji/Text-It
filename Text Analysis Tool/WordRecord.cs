using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Text_Analysis_Tool
{
    //Word Record class that holds data related to a specific word found in the text file
    internal class WordRecord
    {
        private String word;
        private int count;
        private List<int> linesFound;
        private int wordLength;

    public WordRecord(String word,int count, List<int> linesFound, int wordLength)
        {
            this.word = word;
            this.count = count;
            this.linesFound = linesFound;
            this.wordLength = wordLength;
        }

        public String GetWord()
        {
            return word;
        }

        // Returns the count of how many times the word was found
        public int GetCount()
        {
            return count;
        }

        //Increment the word count by 1.
        public void incrementCount()
        {
            this.count++;
        }

        // Returns the list of line numbers where the word was found
        public List<int> GetLinesFound()
        {
            return linesFound;
        }
        // Returns the length of the word
        public int getWordLength()
        {
            return wordLength;
        }
    }
}
