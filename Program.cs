using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity_18_Vowel_Replacer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> originalWords = new List<string>();
            List<string> modifiedWords = new List<string>();

            Console.WriteLine("Enter words (type 'done' when finished):");
            while (true)
            {
                string input = Console.ReadLine().Trim();
                if (input.ToLower() == "done")
                {
                    break;
                }

                if (!string.IsNullOrWhiteSpace(input))
                {
                    originalWords.Add(input);
                }
                else
                {
                    Console.WriteLine("Invalid input - please enter a word or 'done' to finish");
                }
            }
            foreach (string word in originalWords)
            {
                char[] characters = word.ToCharArray();
                for (int i = 0; i < characters.Length; i++)
                {
                    if (IsVowel(characters[i]))
                    {
                        characters[i] = '*';
                    }
                }
                modifiedWords.Add(new string(characters));
            }
            Console.WriteLine("\nResults:");
            Console.WriteLine("Original\tModified");
            Console.WriteLine("--------\t--------");

            for (int i = 0; i < originalWords.Count; i++)
            {
                Console.WriteLine($"{originalWords[i]}\t\t{modifiedWords[i]}");
            }
        }

        static bool IsVowel(char c)
        {
            char lowerC = char.ToLower(c);
            return lowerC == 'a' || lowerC == 'e' || lowerC == 'i' || lowerC == 'o' || lowerC == 'u';
        }
    }
}






