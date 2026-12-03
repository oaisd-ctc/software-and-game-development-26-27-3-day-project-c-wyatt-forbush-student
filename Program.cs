// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");

int deathCount = 0;
int playerHealth = 100;
void DeathLoop()
{
    for(int health = playerHealth; health > 0;)
    {
        Console.WriteLine("Die?, 1 for yes, 2 for no");
        int playerChoice = int.Parse(Console.ReadLine());
        if(playerChoice == 1)
        {
            Death();
            int proceed = int.Parse(Console.ReadLine());
            if(proceed == 1)
            {
                DeathLoop();
            }
            else
            {
                health = 0;

            }
        }
    }
}
void Death()
{
    playerHealth = 0;
    deathCount++;
    Console.WriteLine("You have died " + deathCount + " times.");
    Console.WriteLine("Press 1 to continue."); 
}
DeathLoop();

void Room1()
{
Console.WriteLine("You wake up inside an abandoned temple");
Console.WriteLine("Ahead of you is a door to a dark room");
Console.WriteLine("There is a wooden box beside you. open it? (y to open, n to ignore)");
string openBox = Console.ReadLine();
if (openBox == "y")
    {
        Console.WriteLine("You got an oil lamp!");
        //get oil lamp
    }
else
    {
        Console.WriteLine("You move on to the next room");
    }
}

await Task.Delay(2000);

void Room2()
{
    Console.WriteLine("You walk into the dark room ahead and fall into a pit");
//if you have no oil lamp you fall into pit but if you have oil lamp, below happens
    Console.WriteLine("You find a key and avoid the pit");
    Console.WriteLine("(Press any key to unlock the door infront of you)");
    Console.ReadLine();
}

await Task.Delay(2000);

void Room3()
{
    Console.WriteLine("There is something in this room, you investigate");
    Console.WriteLine("You found a crowbar");
    Console.WriteLine("You move on to the next room");
}

await Task.Delay(2000);

void Room4()
{
    //If (weighted dumbell true)
    Console.WriteLine("You found a weighted dumbell");
}

await Task.Delay(2000);

void Room5()
{
    //If (code papper true)
    Console.WriteLine("You found a code paper");
}

await Task.Delay(2000);

void Room6()
{
    Console.WriteLine("You found a flask, you smell it");
    //If it is water, no scent
    //
}

await Task.Delay(2000);

void Room7()
{
    
}

await Task.Delay(2000);

void Room8()
{
    
}