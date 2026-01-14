// See https://aka.ms/new-console-template for more information

using System;

public class Program
{
    public static void Main(string[] args)
    {
        DiceRoll ds = new DiceRoll();
        
        
        Console.Write("How many dice would you like to roll? ");
        int diceCount;
        if (!int.TryParse(Console.ReadLine(), out diceCount) || diceCount < 1)
        {
            Console.WriteLine("Please enter a number between 1 and 100");
            return;
        }
        int total = 0;
        int [] rolls = new int[diceCount];
        Console.WriteLine("\nRolling dice...\n");
        
        for (int i = 1; i <= diceCount; i++)
        {
            int roll = random.Next(1, 7);
            Console.WriteLine($"Die {i}: {roll}");
            total += roll;
        }
        
        for (int i = 1; i <= diceCount; i++)
        {
            int roll = random.Next(1, 7);
            Console.WriteLine($"Die {i}: {roll}");
            total += roll;
        }
        Console.WriteLine($"\nTotal of all dice: {total}");
    }
}