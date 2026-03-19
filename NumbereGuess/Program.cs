// This is a basic number guessing app

internal class Program
{
    private static void Main(string[] args)
    {
        // Generate a random number and save it in a variable
        Random rand = new Random();
        int num = rand.Next(1, 101);
        Console.WriteLine("The random number is : " + num);
        // declare the boolean to use in the loop
        bool gameOver = false;

        int guessCount = 5;
        int guess;
        Console.WriteLine("------------------------------------------------------------");
        Console.WriteLine("------------------------------------------------------------");
        Console.WriteLine("------------------------------------------------------------");
        
        while (!gameOver && guessCount > 0)
        {


            Console.WriteLine("Please guess the number : ");

             guess = int.Parse(Console.ReadLine());
            Console.WriteLine("You guessed : " + guess);

            if (guess > num)
            {
                Console.WriteLine("Try Guessing low number : !!!");
            }
            else if (guess < num)
            {
                Console.WriteLine(" TRy guessing high number!!!!");
            }
            else
            {
                gameOver = !gameOver;
                break;
            }
            
            guessCount--;
            Console.WriteLine("Guess Left : " + guessCount);

        }

        if(guessCount == 0)
        {
            Console.WriteLine("Sorry, you ran out of guess");
        }
        else
        {
            Console.WriteLine("Winner Winner Chicken Dinner");
        }
    }
}