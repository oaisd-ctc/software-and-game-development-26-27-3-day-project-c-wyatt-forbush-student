// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");

int deathCount = 0;
void DeathLoop()
{
    int playerHealth = 100;
    for(int health = playerHealth; health > 0;)
    {
        Console.WriteLine("Die?, 1 for yes, 2 for no");
        int playerChoice = int.Parse(Console.ReadLine());
        if(playerChoice == 1)
        {
            health = 0;
            deathCount++;
            Console.WriteLine("You have died " + deathCount + " times.");
            Console.WriteLine("Press 1 to continue.");
            int proceed = int.Parse(Console.ReadLine());
            if(proceed == 1)
            {
                DeathLoop();
            }
            else
            {
                break;

            }
        }
    }
}
void PlayerContinue()
{}
DeathLoop();