using System;
using System.Collections.Generic;

namespace Lab_20_list
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> grades = new List<int>();
            Dictionary<char, int> summary = new Dictionary<char, int>
            {
                {'A', 0}, {'B', 0}, {'C', 0}, {'D', 0}, {'F', 0}
            };

            Console.WriteLine("Enter 10 grades:");
            while (grades.Count < 10)
            {
                if (int.TryParse(Console.ReadLine(), out int g) && g >= 0 && g <= 100)
                {
                    grades.Add(g);
                    char letter;
                    switch (g / 10)
                    {
                        case 10:
                        case 9:
                            letter = 'A';
                            break;
                        case 8:
                            letter = 'B';
                            break;
                        case 7:
                            letter = 'C';
                            break;
                        case 6:
                            letter = 'D';
                            break;
                        default:
                            letter = 'F';
                            break;
                    }
                    summary[letter]++;
                }
                else
                {
                    Console.WriteLine("Invalid grade.");
                }
            }

            Console.WriteLine("\nGrade Summary:");
            foreach (var pair in summary)
            {
                Console.WriteLine($"{pair.Key}: {pair.Value}");
            }

            Console.WriteLine("\nAll grades entered:");
            foreach (var grade in grades)
            {
                Console.Write($"{grade} ");
            }
            Console.WriteLine();
        }
    }
}
