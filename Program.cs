namespace Topic_6___Random_Numbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random generator = new Random();
            int randomNumber;
            randomNumber = generator.Next(10);

            Console.WriteLine("My random number is " + randomNumber);
            Console.WriteLine("");

            Console.WriteLine("Here are some random numbers from 1 - 5!");
            Console.Write(generator.Next(1, 6) + " ");
            Console.Write(generator.Next(1, 6) + " ");
            Console.Write(generator.Next(1, 6) + " ");
            Console.Write(generator.Next(1, 6) + " ");
            Console.Write(generator.Next(1, 6) + " ");
            Console.WriteLine(generator.Next(1, 6) + " ");
            Console.WriteLine();

            Console.WriteLine("Here are some random numbers from 0 - 99!");
            Console.Write(generator.Next(100) + " ");
            Console.Write(generator.Next(100) + " ");
            Console.Write(generator.Next(100) + " ");
            Console.Write(generator.Next(100) + " ");
            Console.Write(generator.Next(100) + " ");
            Console.WriteLine(generator.Next(100) + " ");
            Console.WriteLine();

            int num1 = generator.Next(10);
            int num2 = generator.Next(10);
            if (num1 == num2)
            {
                Console.WriteLine("The random numbers were the same. Weird!");
            }
            if (num1 != num2)
            {
                Console.WriteLine("The random numbers were different. That's so random!");
            }

            //Programming tasks

            //Task 1

            int minValue, maxValue;

            Console.WriteLine();
            Console.WriteLine("I will give you a random number. Choose a minimum value:");
            Int32.TryParse(Console.ReadLine(), out minValue);

            Console.WriteLine();
            Console.WriteLine("Choose a maximum value:");
            Int32.TryParse(Console.ReadLine(), out maxValue);

            Console.WriteLine();
            Console.Write("Your random number is: ");
            Console.WriteLine(generator.Next(minValue, (maxValue + 1)));

            //Task 2

            int guessingNumber, guessesRemaining, userGuess;
            guessingNumber = generator.Next(1, 11);
            guessesRemaining = 0;

            Console.WriteLine();
            Console.WriteLine("I have generated a random number from 1 to 10. Guess the number!");
            Int32.TryParse(Console.ReadLine(), out userGuess);

            Console.WriteLine();
            if (userGuess == guessingNumber)
            {
                Console.WriteLine("Wow! You guessed the number first try!");
            }
            else
            {
                guessesRemaining += 1;
                Console.WriteLine("Incorrect. You have " + (5 - guessesRemaining) + " guesses remaining.");
                Console.WriteLine();

                Console.WriteLine("Guess the number!");

                Int32.TryParse(Console.ReadLine(), out userGuess);
                Console.WriteLine();
                if (userGuess == guessingNumber)
                {
                    Console.WriteLine("Wow! You guessed the number!");
                }
                else
                {
                    guessesRemaining += 1;
                    Console.WriteLine("Incorrect. You have " + (5 - guessesRemaining) + " guesses remaining.");
                    Console.WriteLine();

                    Console.WriteLine("Guess the number!");
                    Int32.TryParse(Console.ReadLine(), out userGuess);
                    Console.WriteLine();
                    if (userGuess == guessingNumber)
                    {
                        Console.WriteLine("Wow! You guessed the number!");
                    }
                    else
                    {
                        guessesRemaining += 1;
                        Console.WriteLine("Incorrect. You have " + (5 - guessesRemaining) + " guesses remaining.");
                        Console.WriteLine();

                        Console.WriteLine("Guess the number!");
                        Int32.TryParse(Console.ReadLine(), out userGuess);
                        Console.WriteLine();
                        if (userGuess == guessingNumber)
                        {
                            Console.WriteLine("Wow! You guessed the number!");
                        }
                        else
                        {
                            guessesRemaining += 1;
                            Console.WriteLine("Incorrect. You have " + (5 - guessesRemaining) + " guess remaining.");
                            Console.WriteLine();

                            Console.WriteLine("Guess the number!");
                            Int32.TryParse(Console.ReadLine(), out userGuess);
                            Console.WriteLine();
                            if (userGuess == guessingNumber)
                            {
                                Console.WriteLine("Wow! You guessed the number!");
                            }
                            else
                            {
                                guessesRemaining += 1;
                                Console.WriteLine("You are out of guesses.");
                            }
                        }
                    }
                }
            }

            //Task 3

            num1 = generator.Next(1, 7);
            num2 = generator.Next(1, 7);

            Console.WriteLine();
            Console.WriteLine("You rolled two die! Your rolls were: " + num1 + " and " + num2
                + ". Your rolled a total of " + (num1 + num2) + "!");

            //Task 4

            int magicBallRoll;
            string userQuestion;

            magicBallRoll = generator.Next(1, 6);

            Console.WriteLine();
            Console.WriteLine("Welcome to the Oracle of Delphi. The oracle is currently on vacation, so here's a Magic 8 Ball instead.");
            Console.WriteLine();
            Console.WriteLine("What is your question?");
            userQuestion = Console.ReadLine();

            Console.WriteLine();
            if (magicBallRoll == 1)
            {
                Console.WriteLine("Signs point to yes");
            }
            else if (magicBallRoll == 2)
            {
                Console.WriteLine("Ask again later");
            }
            else if (magicBallRoll == 3)
            {
                Console.WriteLine("Don't count on it");
            }
            else if (magicBallRoll == 4)
            {
                Console.WriteLine("Yes, definitely");
            }
            else if (magicBallRoll == 5)
            {
                Console.WriteLine("Outlook not so good");
            }

            Console.ReadLine();
        }
    }
}
