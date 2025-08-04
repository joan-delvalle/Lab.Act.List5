using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act.List5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> grades = new List<int>();
                int countA = 0, countB = 0, countC = 0, countD = 0, countF = 0;

                Console.WriteLine("Enter 7 student grades (0–100):");

                while (grades.Count < 7)
                {
                    Console.Write($"Grade {grades.Count + 1}: ");
                    string input = Console.ReadLine();

                    if (int.TryParse(input, out int grade) && grade >= 0 && grade <= 100)
                    {
                        grades.Add(grade);

                        int category = grade / 10;

                        switch (category)
                        {
                            case 10: 
                            case 9:
                                countA++;
                                break;
                            case 8:
                                countB++;
                                break;
                            case 7:
                                countC++;
                                break;
                            case 6:
                                countD++;
                                break;
                            default:
                                countF++;
                                break;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid grade. Enter a number between 0 and 100.");
                    }
                }

                Console.WriteLine("\n Grade Classification Summary");
                Console.WriteLine($"A (90–100): {countA}");
                Console.WriteLine($"B (80–89): {countB}");
                Console.WriteLine($"C (70–79): {countC}");
                Console.WriteLine($"D (60–69): {countD}");
                Console.WriteLine($"F (<60):   {countF}");
            
        }

    }
}

