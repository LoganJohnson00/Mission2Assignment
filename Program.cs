// See https://aka.ms/new-console-template for more information

using Mission2Assignment;

public class Program
{
    public static void Main(string[] args)
    {

        Console.Write("How many dice would you like to roll? ");

        if (!int.TryParse(Console.ReadLine(), out int diceCount) || diceCount < 1)
        {
            Console.WriteLine("Please enter a number between 1 and 1000");
            return;
        }
        // Pass user input into DiceRoll
        DiceRoll diceRoll = new DiceRoll(diceCount);


        int[] rolls = diceRoll.RollDice();

        int total = 0;
        foreach (int roll in rolls)
        {
            total += roll;
        }
        
        
        int[] frequencies = new int [6];
        
        foreach (int roll in rolls)
        {
            frequencies[roll - 1]++;
        }
        
        int totalRolls = rolls.Length;
        
        Console.WriteLine("\nHistogram");

        for (int i = 0; i < frequencies.Length; i++)
        {
            int percentage = (int)((frequencies[i] / (double)totalRolls) * 100);
            
            Console.Write($"{i+1}: ");
            Console.WriteLine(new string('*',  percentage));
        }
    }
    
}