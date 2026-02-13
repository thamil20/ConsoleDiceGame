using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;


class ConsoleDiceGame
{
    public static void Main()
    {
        string _;
        Dialogue();
        string input = GetUserInput();
        switch (input)
        {
            case "1":
                Console.WriteLine("Starting the game...\n");
                // For every round in 5 rounds, roll a die for the player and the computer and determine the winner
                PlayGame();
                break;
            case "2":
                Rules();
                Console.WriteLine("Press any key to return to the main menu...\n");
                Console.ReadKey();
                Main();
                break;
            case "3":
                Exit();
                break;
            default:
                Console.WriteLine("\nInvalid choice. Please try again.\n");
                Main();
                break;
        }
    }

    public static void Dialogue()
    {
        Console.WriteLine("Welcome to the Dice Game!");
        Console.WriteLine("1. Start the Game");
        Console.WriteLine("2. Rules");
        Console.WriteLine("3. Exit");
        Console.WriteLine();
    }
    public static string GetUserInput()
    {
        Console.Write("Please enter your choice: ");
        return Console.ReadLine();
    }
    public static void Rules()
    {
        Console.WriteLine("\nThe rules of the game are as follows:");
        Console.WriteLine("1. Each player rolls a die.");
        Console.WriteLine("2. The player with the highest roll wins.");
        Console.WriteLine("3. If there is a tie, players roll again.");
        Console.WriteLine();
    }
    public static void PlayGame()
    {
        int NumberOfRounds = 5;
        int NumberOfPlayers = 2;
        int DiceSides = 6;
        Random rand = new Random();
        int PlayerScore = 0;
        int PlayerRoll = 0;
        int ComputerScore = 0;
        int ComputerRoll = 0;

        for (int i = 0; i < NumberOfRounds; i++)
        {
            Console.WriteLine("***Round " + (i + 1) + "***\n");
            Console.WriteLine("Player press Enter to roll the dice...\n");
            Console.ReadLine();
            Console.WriteLine("Rolling the dice...\n");
            List<int> rolls = RollDice(NumberOfPlayers, DiceSides);
            PlayerRoll = rolls[0];
            Console.WriteLine($"Player rolled {PlayerRoll}. Press any key to continue.\n");
            Console.ReadLine();
            Console.WriteLine("Computer is rolling the dice...\n");
            ComputerRoll = rolls[1];
            Console.WriteLine($"Computer rolled {ComputerRoll}. Press any key to continue.\n");
            if (PlayerRoll > ComputerRoll)
            {
                Console.WriteLine("Player wins this round!\n");
                PlayerScore++;
                Console.WriteLine($"Player Score: {PlayerScore} | Computer Score: {ComputerScore}\n");
            }
            else if (ComputerRoll > PlayerRoll)
            {
                Console.WriteLine("Computer wins this round!\n");
                ComputerScore++;
                Console.WriteLine($"Player Score: {PlayerScore} | Computer Score: {ComputerScore}\n");
            }
            else // No points awarded for a tie, repeat the round
            {
                Console.WriteLine("It's a tie! Repeat this round!\n");
                i--; // Repeat the round
                Console.WriteLine($"Player Score: {PlayerScore} | Computer Score: {ComputerScore}\n");
            }
        }    
        DetermineWinner(PlayerScore, ComputerScore);
        Console.WriteLine("Press any key to return to the main menu...\n");
        Console.ReadLine();
        Main();
    }

    public static List<int> RollDice(int NumberOfPlayers, int DiceSides)
    {
        Random rand = new Random();
        List<int> rolls = new List<int>();
        for (int i = 0; i < NumberOfPlayers; i++)
        {
            rolls.Add(rand.Next(1, DiceSides + 1));
        }
        return rolls;
    }
    public static void DetermineWinner(int PlayerScore, int ComputerScore)
    {
        Console.WriteLine("***Game Over!***\n");
        if (PlayerScore > ComputerScore)
        {
            Console.WriteLine("Congratulations! You win the game!\n");
        }
        else if (ComputerScore > PlayerScore)
        {
            Console.WriteLine("Computer wins the game! Better luck next time!\n");
        }
        else
        {
            Console.WriteLine("It's a tie! What a close game!\n");
        }
    }
    public static void Exit()
    {
        Console.WriteLine("\nThank you for playing the Dice Game! Goodbye!\n");
    }
}

