using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Text_Analysis_Tool
{
    //Node class for holding WordRecord in the BST for a word.
    internal class Node
    {
        private WordRecord wordRecord;
        public Node left;
        public Node right;
        public int height;
        public Node(WordRecord wordRecord)
        {
            this.wordRecord = wordRecord;
            this.left = null;
            this.right = null;
            this.height = 1;
        }
        public WordRecord GetWordRecord() 
        {
            return wordRecord;
        }
        
    }
}
