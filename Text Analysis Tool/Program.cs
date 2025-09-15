using Text_Analysis_Tool;

internal class Program
{
    private static void Main(string[] args)
    {
        WordTree wordTree = new WordTree();
        FileProcessor.readFileWords("sherlockHolmes.txt");
        String userInput;
        String word;
        int occurrence;

        do
        {
            Console.WriteLine("""
            This is a text Analysis Tool - 

            Please select an option below to interact with this tool.

            1) Display the number of unique words in the text file.

            2) Display all the words and number of occurrence - any order.

            3) Display all the words and number of occurrence - Ascending order.

            4) Output the longest word stored and the number of occurrences.

            5) Display the most frequent word and its number of occurrence.

            6) Given a specific word, output the file line numbers where the word was found.

            7) Given a specific word, output the word’s frequency.

            8) Exit Program.

            """);
            Console.WriteLine("Please Enter an option");
            userInput = Console.ReadLine();
            switch (userInput)
            {
                case "1":
                    occurrence = wordTree.GetUniqueWordCount();
                    Console.WriteLine("The number of unique words in the text file is " + occurrence+" words");
                    break;
                case "2":
                    Console.WriteLine("Words and Occurrence  - Any Order ");
                    wordTree.DisplayTreePreOrder();
                    break;
                case "3":
                    Console.WriteLine("Words and Occurrence -  Ascending Order");
                    wordTree.DisplayTreeInAscendingOrder();
                    break;
                case "4":
                    (String longestword, occurrence) = wordTree.GetLongestWord();
                    Console.WriteLine($"The Longest word in this text file is \"{longestword.ToUpper()}\" with Occurrence: {occurrence}");
                    break;
                case "5":
                    (String mostFrequentWord, occurrence) = wordTree.GetMostFrequentWord();
                    Console.WriteLine($"The most Frequent word in this text file is \"{mostFrequentWord.ToUpper()}\" with Occurrence: {occurrence}");
                    break;
                case "6":
                    Console.WriteLine("Please Enter Word");
                    word = Console.ReadLine();
                    List<int> wordLocations = wordTree.GetLinesWordIsLocated(word.ToLower());
                    Console.WriteLine("The Word " + word.ToUpper() + " is located at lines :");
                    Console.WriteLine(String.Join(",", wordLocations));
                    break;

                case "7":
                    Console.WriteLine("Please Enter Word");
                    word = Console.ReadLine();
                    int wordFrequency = wordTree.GetWordFrequency(word.ToLower());
                    if (wordFrequency > 0)
                    {
                        Console.WriteLine($"The Frequency for \"{word.ToUpper()}\" is {wordFrequency}");
                    }
                    else
                    {
                        Console.WriteLine("Word Not Found");
                    }
                    break;
                case "8":
                    Console.WriteLine("Exiting...");
                    break;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            Console.Clear();
        } while (!userInput.Equals("8"));
        
    }
}