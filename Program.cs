using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Lab3._2_Chin_YiChiu
{
    class Program
    {
        static void Main(string[] args)
        {

            string trainingFile = "C:\\Users\\chiny\\OneDrive - Champlain Regional College\\CS\\IT\\2025FallSemester1\\.NetDev\\lab3.2-cypher\\TheRaven.txt";
            string scrambledFile = "C:\\Users\\chiny\\OneDrive - Champlain Regional College\\CS\\IT\\2025FallSemester1\\.NetDev\\lab3.2-cypher\\Encrypted.txt";
            string outputFile = "result.txt";

            try
            {
                string trainingText = File.ReadAllText(trainingFile);
                Console.WriteLine($"Reading input file \"{trainingFile}\"...\n");
                Console.WriteLine("--- Training File Content ---");
                Console.WriteLine(trainingText);
                Console.WriteLine("-----------------------------\n");

                int trainingLines = File.ReadAllLines(trainingFile).Length;
                int trainingChars = trainingText.Length;

                Console.WriteLine($"Length of input file is {trainingLines} lines, and {trainingChars} characters.");

                var trainingCounts = CountLetters(trainingText);
                var topTwoTraining = trainingCounts.OrderByDescending(x => x.Value).Take(2).ToList();
                Console.WriteLine($"The two most occurring characters are {topTwoTraining[0].Key} and {topTwoTraining[1].Key}, " +
                                  $"occurring {topTwoTraining[0].Value} times and {topTwoTraining[1].Value} times.\n");

                string scrambledText = File.ReadAllText(scrambledFile);
                Console.WriteLine($"Reading the encrypted file \"{scrambledFile}\"...\n");
                Console.WriteLine("--- Scrambled File Content ---");
                Console.WriteLine(scrambledText);
                Console.WriteLine("------------------------------\n");

                var scrambledCounts = CountLetters(scrambledText);
                var scrambledMost = scrambledCounts.OrderByDescending(x => x.Value).First();

                Console.WriteLine($"The most occurring character is {scrambledMost.Key}, occurring {scrambledMost.Value} times.");

                char trainingMostLetter = topTwoTraining[0].Key;
                int shift = (scrambledMost.Key - trainingMostLetter + 26) % 26;
                Console.WriteLine($"A shift factor of {shift} has been determined.\n");

                string decoded = Decode(scrambledText, shift);

                File.WriteAllText(outputFile, decoded);
                Console.WriteLine($"Writing output file now to \"{outputFile}\"...\n");

                Console.WriteLine("Display the decoded file? (y/n)");
                string choice = Console.ReadLine();
                if (choice?.ToLower() == "y")
                {
                    Console.WriteLine("\n--- Decoded Output ---");
                    Console.WriteLine(decoded);
                    Console.WriteLine("----------------------\n");
                }
            }
            catch (Exception) 
            {
                throw; 
            }

        }

        static Dictionary<char, int> CountLetters(string text)
        {
            Dictionary<char, int> counts = new Dictionary<char, int>();
            foreach (char c in text.ToUpper())
            {
                if (char.IsLetter(c))
                {
                    if (!counts.ContainsKey(c)) counts[c] = 0;
                    counts[c]++;
                }
            }
            return counts;
        }

        static string Decode(string text, int shift)
        {
            StringBuilder result = new StringBuilder();


            foreach (char c in text)
            {
                if (!char.IsLetter(c))
                {
                    result.Append(c);
                }
                else
                {
                    char offset = char.IsUpper(c) ? 'A' : 'a';

                    int charIndex = c - offset;

                    int newIndex = (charIndex - shift + 26) % 26;

                    char decodedChar = (char)(newIndex + offset);
                    result.Append(decodedChar);
                }
            }

            return result.ToString();
        }
    }
}
