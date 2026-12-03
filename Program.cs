int deathCount = 0;
int playerHealth = 100;
void DeathLoop()
{
    for(int health = playerHealth; playerHealth > 0;)
    {
        Console.WriteLine("You have died");
        /*int playerChoice = int.Parse(Console.ReadLine());
        if(playerChoice == 1)
        {*/
            Death();
        //}
    }
}
void Death()
{
    deathCount++;
    Console.WriteLine("You have died " + deathCount + " times.");
    Console.WriteLine("Press 1 to continue.");
    int proceed = int.Parse(Console.ReadLine());
            if(proceed == 1)
            {
                Room1();
            }
            else
            {
                playerHealth = 0;
            } 
}
DeathLoop();


if (deathCount == 0)
{
    Room1();
}


void Room1()
{
Console.WriteLine("You wake up inside an abandoned temple");
Console.WriteLine("Ahead of you is a door to a dark room");
Console.WriteLine("There is a wooden box beside you. open it? (y/n)");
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

Room2();
void Room2()
{
    Console.WriteLine("You walk into the dark room ahead and fall into a pit");
//if you have no oil lamp you fall into pit and DeathLoop() is called but if you have oil lamp, below happens
    Console.WriteLine("You find a key and avoid the pit");
    Console.WriteLine("(Enter any key to unlock the door infront of you)");
    Console.ReadLine();
    Console.WriteLine("You move on to the next room");
}

await Task.Delay(2000);

Room3();
void Room3()
{
    Console.WriteLine("There is something in this room, you investigate and find a crowbar");
    Console.WriteLine("(Enter any key to use the crowbar on the door)");
    Console.ReadLine();
    Console.WriteLine("You move on to the next room");
}

await Task.Delay(2000);

Room4();
void Room4()
{
    //If if you get a dumbell (25% chance)
    Console.WriteLine("You found a weighted dumbell");
    Console.WriteLine("(Enter any key to move on)");
    Console.ReadLine();
    Console.WriteLine("You move on to the next room");
}

await Task.Delay(2000);

Room5();
void Room5()
{
    //If you get a code (25% chance)
    Console.WriteLine("You found a code paper");
    Console.WriteLine("(Enter any key to move on)");
    Console.ReadLine();
    Console.WriteLine("You move on to the next room");
}

await Task.Delay(2000);

Room6();
void Room6()
{
    Console.WriteLine("You found a flask, you smell it");
    //If it is water, no scent
    //If it is poison, it smells like cinnimon
    //If it is lighter fluid, it smells like sulfur
    Console.WriteLine("Drink the liquid? (y/n)");
    string drink = Console.ReadLine();
    if (drink == "y")
    {
        //poison and lighter fluid starts DeathLoop(), water does nothing
    }
    else
    {
        Console.WriteLine("You decide not to drink and move on");
    }
    Console.WriteLine("(Enter any key to move on)");
    Console.ReadLine();
    Console.WriteLine("You move on to the next room");
}

await Task.Delay(2000);

Room7();
void Room7()
{
    //If hatchet spawns (25% chance)
    Console.WriteLine("You found a hatchet");
}

await Task.Delay(2000);

Room8();
void Room8()
{
    Console.WriteLine("There is a lion blocking the way");
    Console.WriteLine("Do you fight? (y/n)");
    string fight = Console.ReadLine();
    if (fight == "n")
    {
        Console.WriteLine("THE LION GOT YOU!!!!");
        //DeathLoop();
    }
else
    {
        Console.WriteLine("How do you fight the lion?");
        //you try three options, burn, chop, or distract
        //these require their respective items, if you have none of these and you chose an option DeathLoop()
    }
} 

=======
  
DeathLoop();
Random rng = new Random();
List<string> found = new();
string? flaskLiquid = null;

string[] liquids =
{
    "There is no smell, you assume it's water",
    "The liquid smells faintly of cinnamon",
    "The liquid smells of sulfur"
};

foreach (var item in InventoryOfItems.Items)
{
    if (rng.NextDouble() < item.Value.FindChance)
    {
        found.Add(item.Value.Title);

        if (item.Key == 6)
        {
            flaskLiquid = liquids[rng.Next(liquids.Length)];
           
        }
    }
}
if (flaskLiquid != null)
{
    Console.WriteLine($"{flaskLiquid}.");
}
 if (flaskLiquid == liquids[1])
            {
                Console.WriteLine($"You've been poisoned, you have {4} rooms remaining.");
            }
    static class InventoryOfItems
{
    public record Item( double FindChance, string Title);
    public static readonly Dictionary<int, Item> Items = new()
    {
        [1] = new(1, "an oil lamp that's very low on fuel"),
        [2] = new(1, "a small silver key"),
        [3] = new(1, "a rusty crowbar"),
        [4] = new(0.25, "a small, 20kg dumbell"),
        [5] = new(0.25, "A paper, it reads 'VII IX IV III'"),
        [6] = new(1, "an old flask with an unknown liquid inside"),
        [7] = new(0.25, "a small hatchet"),
        [8] = new(0.25, "a satchel filled with cured meats"),
    };

}

