using System;

namespace FirstApp
{
    public class Task5
    {
        public static void Run()
        {
            int n;

            while (true)
            {
                Console.Write("Enter a positive integer n: ");
                string? input = Console.ReadLine();

                if (int.TryParse(input, out n) && n >= 1)
                {
                    break;
                }

                Console.WriteLine("Invalid input! Please enter a number greater than or equal to 1.");
            }

            int sum = 0;

            for (int i = 1; i <= n; i++)
            {
                if (i % 2 != 0)
                {
                    sum += i;
                }
            }

            Console.WriteLine($"Sum of odd numbers from 1 to {n} = {sum}");
        }
    }
}
