using System;

namespace FirstApp
{
    public class Task4
    {
        public static void Run()
        {
            string secretWord = "CSharp";
            int attempts = 0;

            while (true)
            {
                Console.Write("Guess the secret word: ");
                string? guess = Console.ReadLine()?.Trim();
                attempts++;

                if (guess == secretWord)
                {
                    Console.WriteLine("Congratulations! You guessed the word correctly.");
                    break;
                }
                else
                {
                    Console.WriteLine("Wrong guess. Try again.");
                }
            }

            Console.WriteLine($"Total attempts: {attempts}");
        }
    }
}
