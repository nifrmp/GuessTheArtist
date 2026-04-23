using System;
using System.Threading;

class Program
{
    static void Main()
    {
        bool playAgain = true;

        while (playAgain)
        {
            Console.Clear();
            Console.Title = "Guess the Artist";

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("♪ ♫ ♪ ♫ ♪ ♫ ♪ ♫ ♪ ♫ ♪ ♫ ♪");
            Console.WriteLine("      GUESS THE ARTIST");
            Console.WriteLine("♪ ♫ ♪ ♫ ♪ ♫ ♪ ♫ ♪ ♫ ♪ ♫ ♪");
            Console.ResetColor();

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Choose a difficulty: easy, medium, or hard");
            Console.ResetColor();
            Console.Write("Enter difficulty: ");
            string difficulty = Console.ReadLine().ToLower();

            string[] clues;
            string[] answers;

            if (difficulty == "easy")
            {
                clues = new string[]
                {
                    "I sang 'Shape of You'.",
                    "I sang 'Bad Guy'.",
                    "I sang 'God's Plan'."
                };

                answers = new string[]
                {
                    "Ed Sheeran",
                    "Billie Eilish",
                    "Drake"
                };
            }
            else if (difficulty == "medium")
            {
                clues = new string[]
                {
                    "I sang 'Halo'.",
                    "I sang 'Blinding Lights'.",
                    "I sang 'Levitating'."
                };

                answers = new string[]
                {
                    "Beyonce",
                    "The Weeknd",
                    "Dua Lipa"
                };
            }
            else
            {
                clues = new string[]
                {
                    "I sang 'Super Bass'.",
                    "I sang 'Good Days'.",
                    "I sang 'As It Was'."
                };

                answers = new string[]
                {
                    "Nicki Minaj",
                    "SZA",
                    "Harry Styles"
                };
            }

            int score = 0;

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Get ready...");
            Console.ResetColor();
            Thread.Sleep(1000);

            for (int i = 0; i < clues.Length; i++)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("----------------------------------");
                Console.WriteLine("Question " + (i + 1));
                Console.WriteLine("----------------------------------");
                Console.ResetColor();

                Console.WriteLine("Clue: " + clues[i]);
                Console.Write("Your guess: ");
                string userGuess = Console.ReadLine();

                if (userGuess.ToLower() == answers[i].ToLower())
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Correct!");
                    Console.ResetColor();
                    score++;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Wrong!");
                    Console.ResetColor();
                    Console.WriteLine("Correct answer: " + answers[i]);
                }

                Console.WriteLine();
                Thread.Sleep(800);
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("==================================");
            Console.WriteLine("            GAME OVER");
            Console.WriteLine("==================================");
            Console.ResetColor();

            Console.WriteLine("Your score: " + score + "/" + clues.Length);

            if (score == clues.Length)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Amazing! You got everything right!");
            }
            else if (score >= 2)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Nice job! You know your music.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Keep practicing and try again!");
            }

            Console.ResetColor();
            Console.WriteLine();
            Console.Write("Do you want to play again? (yes/no): ");
            string response = Console.ReadLine().ToLower();

            if (response != "yes")
            {
                playAgain = false;
            }
        }

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("Thanks for playing Guess the Artist!");
        Console.ResetColor();
    }
}