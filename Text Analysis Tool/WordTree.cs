using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Text_Analysis_Tool
{
    internal class WordTree
    {
        private static Node root;

        // Adds a word to the tree.
        public void AddWord(String word,int lineFound)
        {
            root = AddWordHelper(root, word,lineFound);
        }

        // Recursive helper method to add a word and update the tree.
        private Node AddWordHelper(Node node,String word,int lineFound)
        {
            if (node == null)
            {
                Node newNode = new Node(new WordRecord(word,1,new List<int> { lineFound},word.Length));
                return newNode;
            }
            else if (node.GetWordRecord().GetWord().CompareTo(word) > 0)
            {
                node.left = AddWordHelper(node.left, word,lineFound);
            }
            else if (node.GetWordRecord().GetWord().CompareTo(word) < 0)
            {
                node.right = AddWordHelper(node.right, word,lineFound);
            }else
            {
                node.GetWordRecord().incrementCount();
                node.GetWordRecord().GetLinesFound().Add(lineFound);
                return node;
            }
            UpdateHeight(node);
            int balance = GetBalanceFactor(node);

            if (balance > 1 && word.CompareTo(node.left.GetWordRecord().GetWord()) < 0)
            {
                return RotateRight(node);
            }

            if (balance < -1 && word.CompareTo(node.right.GetWordRecord().GetWord()) > 0)
            {
                return RotateLeft(node);
            }

            if (balance > 1 && word.CompareTo(node.left.GetWordRecord().GetWord()) > 0)
            {
                node.left = RotateLeft(node.left);
                return RotateRight(node);
            }

            if (balance < -1 && word.CompareTo(node.right.GetWordRecord().GetWord()) < 0)
            {
                node.right = RotateRight(node.right);
                return RotateLeft(node);
            }
            return node;
        }

        // Returns and display the words in BST in ascending order
        public void DisplayTreeInAscendingOrder()
        {
            DisplayTreeInOrderHelper(root);   
        }

        // Recursive helper method for in-order traversal
        private void DisplayTreeInOrderHelper(Node node)
        {
            if (node != null)
            {
                DisplayTreeInOrderHelper(node.left);
                Console.WriteLine($"Word: {node.GetWordRecord().GetWord(),-15} Occurrence: {node.GetWordRecord().GetCount()}");
                DisplayTreeInOrderHelper(node.right);
            }
        }

        // // Returns and display the words in BST in Preorder
        public void DisplayTreePreOrder()
        {
            DisplayTreePreOrderHelper(root);
        }

        // Recursive helper method for pre-order traversal
        private void DisplayTreePreOrderHelper(Node node)
        {
            if (node != null)
            {
                Console.WriteLine($"Word: {node.GetWordRecord().GetWord(),-15} Occurrence: {node.GetWordRecord().GetCount()}");
                DisplayTreePreOrderHelper(node.left);
                DisplayTreePreOrderHelper(node.right);
            }
        }

        // Returns the frequency of a specified word in the BST tree
        public int GetWordFrequency(String word)
        {
            Node wordNode = FindWordNode(root, word);
            if (wordNode != null)
            {
                WordRecord wordRecord = wordNode.GetWordRecord();
                int wordFrequency = wordRecord.GetCount();
                return wordFrequency;
            }
            return 0;  
        }

        // Recursively searches the binary Search Tree for a node containing the specified word and return the node
        private Node FindWordNode(Node node,String word)
        {
            if (node == null)
            {
                return null;
            }
            if(node.GetWordRecord().GetWord().Equals(word))
            {
                return node;
            }
            
            if (node.GetWordRecord().GetWord().CompareTo(word) > 0)
            {
                return FindWordNode(node.left, word);
            }
            if (node.GetWordRecord().GetWord().CompareTo(word) < 0)
            {
                return FindWordNode(node.right, word);
            }
            return null;
        }

        // Returns a list of line numbers where the specified word is found in the text
        public List<int> GetLinesWordIsLocated(String word)
        {
            Node wordNode = FindWordNode(root, word);
            if (wordNode != null)
            {
                WordRecord wordRecord = wordNode.GetWordRecord();
                List<int> wordLocation = wordRecord.GetLinesFound();
                return wordLocation;
            }
            return new List<int>();

        }

        // Returns the number of unique words in the Binary Search Tree
        public int GetUniqueWordCount()
        {
            return GetWordCountHelper(root);
        }
        private int GetWordCountHelper(Node node)
        {
            if (node == null){
                return 0;
            }
            int count = 0;
            if (node.GetWordRecord().GetCount() == 1)
            {
                count = 1;
            }
            int leftCount = GetWordCountHelper(node.left);
            int rightCount = GetWordCountHelper (node.right);
            return leftCount+rightCount+count;
        }

        // Returns a tuple containing the longest word and its count
        public (String,int) GetLongestWord()
        {
            Node longestNodeWord = GetLongestWordHelper(root,null);
            String longestWord = longestNodeWord.GetWordRecord().GetWord();
            int occurrence = longestNodeWord.GetWordRecord().GetCount();
            return (longestWord,occurrence);
        }

        // Recursive helper method to find the node containing the longest word in the Binary Search Tree
        private Node GetLongestWordHelper(Node node,Node longestNodeWord)
        {
            if (node == null)
            {
                return longestNodeWord;
            }
            if (longestNodeWord == null || node.GetWordRecord().GetWord().Length > longestNodeWord.GetWordRecord().GetWord().Length)
            {
                longestNodeWord = node;
            }
            Node longestNodeWordLeftSide = GetLongestWordHelper(node.left, longestNodeWord);
            Node longestNodeWordRightSide = GetLongestWordHelper(node.right, longestNodeWord);
            if (longestNodeWordLeftSide != null && (longestNodeWord == null || longestNodeWordLeftSide.GetWordRecord().GetWord().Length > longestNodeWord.GetWordRecord().GetWord().Length))
            {
                longestNodeWord = longestNodeWordLeftSide;
            }
            if (longestNodeWordRightSide != null && (longestNodeWord == null || longestNodeWordRightSide.GetWordRecord().GetWord().Length > longestNodeWord.GetWordRecord().GetWord().Length))
            {
                longestNodeWord = longestNodeWordRightSide;
            }
            return longestNodeWord;
        }

        // Returns a tuple containing the most frequent word and its count
        public (String,int) GetMostFrequentWord()
        {
            Node mostFrequentNodeWord = GetMostFrequentWordHelper(root,null);
            String mostFrequentWord = mostFrequentNodeWord.GetWordRecord().GetWord();
            int count = mostFrequentNodeWord.GetWordRecord().GetCount();
            return (mostFrequentWord, count);
        }

        // Recursive helper method to find the node containing the most frequent word in the Binary Search Tree
        private Node GetMostFrequentWordHelper(Node node,Node mostFrequentWord)
        {
            if (node == null)
            {
                return mostFrequentWord;
            }
            if (mostFrequentWord == null || node.GetWordRecord().GetCount() > mostFrequentWord.GetWordRecord().GetCount())
            {
                mostFrequentWord = node;
            }
            Node mostFrequentWordLeftSide = GetMostFrequentWordHelper(node.left, mostFrequentWord);
            Node mostFrequentWordRightSide = GetMostFrequentWordHelper(node.right, mostFrequentWord);
            if (mostFrequentWordLeftSide != null && (mostFrequentWord == null || mostFrequentWordLeftSide.GetWordRecord().GetCount() > mostFrequentWord.GetWordRecord().GetCount()))
            {
                mostFrequentWord = mostFrequentWordLeftSide;
            }
            if (mostFrequentWordRightSide != null && (mostFrequentWord == null || mostFrequentWordRightSide.GetWordRecord().GetCount() > mostFrequentWord.GetWordRecord().GetCount()))
            {
                mostFrequentWord = mostFrequentWordRightSide;
            }
            return mostFrequentWord;

        }

        // Returns the height of the node.
        private int GetHeight(Node node)
        {
            if (node == null) return 0;
            return node.height;
        }

        // Updates the height of the node based on the heights of its children
        private void UpdateHeight(Node node)
        {
            node.height = 1 + Math.Max(GetHeight(node.left), GetHeight(node.right));
        }

        // Returns the balance factor of a node.
        private int GetBalanceFactor(Node node)
        {
            if (node == null)
            {
                return 0;
            }
            return GetHeight(node.left) - GetHeight(node.right);
        }

        // Performs a left rotation on the given node to balance the tree
        private Node RotateLeft(Node y)
        {
            Node x = y.right;
            Node T2 = x.left;
            x.left = y;
            y.right = T2;

            UpdateHeight(y);
            UpdateHeight(x);

            return x;
        }

        // Performs a right rotation on the given node to balance the tree
        private Node RotateRight(Node x)
        {
            Node y = x.left;
            Node T2 = y.right;

            y.right = x;
            x.left = T2;


            UpdateHeight(x);
            UpdateHeight(y);


            return y;
        }
    }
}
