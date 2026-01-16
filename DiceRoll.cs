namespace Mission2Assignment
{
    internal class DiceRoll
    {
        private int diceCount;
        private Random random;

        // Constructor - Receives input from the program
        public DiceRoll(int diceCount)
        {
            this.diceCount = diceCount;
            random = new Random();
        }
        
        // Rolls dice and prints each roll
        public int[] RollDice()
        {
            int[] rolls = new int[diceCount * 2];
            int index = 0;

            Console.WriteLine("\nRolling dice...\n");
            
            for (int i = 1; i <= diceCount; i++)
            {
                for (int die = 1; die <= 2; die++)
                {
                    int roll = random.Next(1, 7);
                    rolls[index++] = roll;
                }
            }
            return rolls;
        }
    }
}
