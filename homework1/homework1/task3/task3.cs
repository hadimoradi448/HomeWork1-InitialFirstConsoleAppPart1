using System;

namespace FirstApp
{
    public class Task3
    {
        public static void Run()
        {
            int secret = 7;
            bool guessed = false;

            for (int attempt = 1; attempt <= 5; attempt++)
            {
                Console.Write($"Attempt {attempt}/5 - Enter your guess (1-10): ");
                int guess = int.Parse(Console.ReadLine()!);

                if (guess == secret)
                {
                    Console.WriteLine("Congratulations! You guessed the number correctly.");
                    guessed = true;
                    break;
                }
                else
                {
                    Console.WriteLine("Wrong guess. Try again.");
                }
            }

            if (!guessed)
            {
                Console.WriteLine($"Sorry, you failed. The correct number was {secret}.");
            }
        }
    }
}
