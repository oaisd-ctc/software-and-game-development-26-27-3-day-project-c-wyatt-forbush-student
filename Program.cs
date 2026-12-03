int deathCount = 0;
int playerHealth = 100;
void DeathLoop()
{
    for(int health = playerHealth; playerHealth > 0;)
    {
        Console.WriteLine("Die?, 1 for yes, 2 for no");
        int playerChoice = int.Parse(Console.ReadLine());
        if(playerChoice == 1)
        {
            Death();
        }
    }
}
void Death()
{
    playerHealth = 0;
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
                playerHealth = 0;
            }
}
DeathLoop();
void room()
{

}