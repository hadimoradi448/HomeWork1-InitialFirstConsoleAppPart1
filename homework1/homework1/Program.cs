using System;
using System.Text;

namespace FirstApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            

            while (true)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("      Initial First App - Exercises     ");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Exercise 1 (Variables & Const)");
                Console.WriteLine("2. Exercise 2 (Type Conversion & Input)");
                Console.WriteLine("3. Exercise 3 (Guess Number)");
                Console.WriteLine("4. Exercise 4 (Guess Word)");
                Console.WriteLine("5. Exercise 5 (Sum of Odd Numbers)");
                Console.WriteLine("0. Exit");
                Console.WriteLine("========================================");
                Console.Write("Please enter exercise number: ");

                string? choice = Console.ReadLine()?.Trim();

                if (choice == "0")
                {
                    Console.WriteLine("\nExiting program. Goodbye!");
                    return;
                }

                Console.Clear();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("=== Exercise 1: Variables & Const ===\n");
                        Task1.Run();
                        break;

                    case "2":
                        Console.WriteLine("=== Exercise 2: Type Conversion & Input ===\n");
                        Task2.Run();
                        break;

                    case "3":
                        Console.WriteLine("=== Exercise 3: Guess Number ===\n");
                        Task3.Run();
                        break;

                    case "4":
                        Console.WriteLine("=== Exercise 4: Guess Word ===\n");
                        Task4.Run();
                        break;

                    case "5":
                        Console.WriteLine("=== Exercise 5: Sum of Odd Numbers ===\n");
                        Task5.Run();
                        break;

                    default:
                        Console.WriteLine("Invalid option! Please enter a number between 0 and 5.");
                        break;
                }

                Console.WriteLine("\n----------------------------------------");
                Console.WriteLine("Press any key to return to main menu...");
                Console.ReadKey();
            }
        }
    }
}
