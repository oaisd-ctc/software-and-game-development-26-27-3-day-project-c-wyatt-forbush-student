int deathCount = 0;
int playerHealth = 100;
int poisonRooms = 0;
HashSet<int> notRolled = new() { 1, 8, 9 };
Random rng = new Random();
List<string> found = new();
string? flaskLiquid = null;

string[] liquids =
{
    "There is no smell, you assume it's water",
    "The liquid smells faintly of cinnamon",
    "The liquid smells of sulfur",
};

bool PlayerHas(int id) => found.Contains(InventoryOfItems.Items[id].Title);

Action[] rooms = { Room1, Room2, Room3, Room4, Room5, Room6, Room7, Room8 };
bool keepPlaying = true;
string Name(int id)
{
    string i = InventoryOfItems.Items[id].Title;
    return char.ToLower(i[0]) + i.Substring(1);
}
while (keepPlaying)
{
    RunStart();
    foreach (var room in rooms)
    {
        Console.Clear();
        room();
        if (playerHealth <= 0)
            break;
        await Task.Delay(2000);
    }
    if (poisonRooms > 0 && PlayerHas(9))
    {
        Console.WriteLine(
            "The golden idol leaves with you, and once you make it home you place it on the shelf above your bed."
        );
        Console.WriteLine(
            "The idol seems to detect the poison in your system activating its curse, and as if by divine intervention the shelf breaks, sending the idol crashing down onto you."
        );
        playerHealth = 0;
    }
    else if (playerHealth > 0 && PlayerHas(9))
    {
        Console.WriteLine(
            "You escaped with the idol! You keep it on the shelf above your bed, the idol's curse laying dormant."
        );
        break;
    }
    else if (playerHealth > 0 && poisonRooms > 0)
    {
        Console.WriteLine(
            "You reach the exit of the temple, but the affects of the poison begin taking hold. Death becomes inevitable."
        );
        playerHealth = 0;
    }
    else if (playerHealth > 0)
    {
        Console.WriteLine("You escaped the temple!");
        break;
    }
    keepPlaying = DeathLoop();
}

void RunStart()
{
    playerHealth = 100;
    poisonRooms = 0;
    found.Clear();
    flaskLiquid = null;

    foreach (var item in InventoryOfItems.Items)
    {
        if (notRolled.Contains(item.Key))
            continue;
        if (rng.NextDouble() < item.Value.FindChance)
        {
            found.Add(item.Value.Title);

            if (item.Key == 6)
            {
                flaskLiquid = liquids[rng.Next(liquids.Length)];
            }
        }
    }
}

bool DeathLoop()
{
    deathCount++;
    Console.WriteLine("You died!");
    Console.WriteLine($"You have died {deathCount} time(s).");
    Console.WriteLine("Press any key to continue playing");
    Console.ReadKey(true);
    return true;
}
void Room1()
{
    Console.WriteLine("You wake up inside an abandoned temple");
    Console.WriteLine("Ahead of you is a door to a dark room");
    Console.WriteLine("There is a wooden box beside you. open it? (y/n)");
    string? openBox = Console.ReadLine();
    if (openBox == "y")
    {
        Console.WriteLine($"You rummage through the box, and you find {Name(1)}.");
        found.Add(InventoryOfItems.Items[1].Title);
    }
    else
    {
        Console.WriteLine("You move on to the next room");
    }
}
void Room2()
{
    Console.WriteLine("You walk into the dark room ahead");
    if (!PlayerHas(1))
    {
        Console.WriteLine("Unable to see where you're going, you fall into a pit.");
        playerHealth = 0;
        return;
    }
    //if you have no oil lamp you fall into pit and DeathLoop() is called but if you have oil lamp, below happens
    Console.WriteLine("The lamp lights the way, revealing a large pit in the middle of the room.");
    Console.WriteLine(
        $"On the pit's edge, you see {Name(2)}. You pick it up and move to the door."
    );
    Console.WriteLine("(Enter any key to unlock the door infront of you)");
    Console.ReadLine();
    Console.WriteLine("You move on to the next room");
}
void Room3()
{
    Console.WriteLine($"There is something in this room, you investigate and find {Name(3)}");
    Console.WriteLine("(Enter any key to use the crowbar on the door)");
    Console.ReadLine();
    Console.WriteLine("You move on to the next room");
}
void Room4()
{
    if (PlayerHas(4))
    {
        Console.WriteLine($"You found {Name(4)}");
    }
    else
    {
        Console.WriteLine(
            "You find an old journal. You flip the pages until you find the only one with writing."
        );
        Console.WriteLine("It reads 'YOU WILL NEVER ESCAPE'. That's all you find in the room.");
    }
    Console.WriteLine("(Enter any key to move on)");
    Console.ReadLine();
    Console.WriteLine("You move on to the next room");
}
void Room5()
{
    //If you get a code (25% chance)
    if (PlayerHas(5))
    {
        Console.WriteLine($"You found {Name(5)}");
    }
    else
    {
        Console.WriteLine("The faint glow of your lamp illuminates the room, revealing nothing.");
    }
    Console.WriteLine("(Enter any key to move on)");
    Console.ReadLine();
    Console.WriteLine("You move on to the next room");
}
void Room6()
{
    Console.WriteLine($"You found {Name(6)}, you smell it");
    Console.WriteLine($"{flaskLiquid}.");
    Console.WriteLine("Drink the liquid? (y/n)");
    string? drink = Console.ReadLine();
    if (drink == "y")
    {
        if (flaskLiquid == liquids[1] || flaskLiquid == liquids[2])
        {
            poisonRooms = 1;
            Console.WriteLine(
                $"You have been poisoned! You feel the effect slowly spreading through your body, a faint feeling that gnaws at your mind."
            );
        }
        else
        {
            Console.WriteLine("Your assumption was right, it was just water.");
        }
    }
    else
    {
        Console.WriteLine("You decide not to drink and move on");
    }
    Console.WriteLine("(Enter any key to move on)");
    Console.ReadLine();
    Console.WriteLine("You move on to the next room");
}
void Room7()
{
    //If hatchet spawns (25% chance)
    if (PlayerHas(7))
        Console.WriteLine($"You found {Name(7)}");
    if (PlayerHas(5))
    {
        Console.WriteLine(
            "You spot a small lockbox in the corner of the room, maybe that's what the paper is for? Investigate y) Yes, N) No"
        );
        string? investigate = Console.ReadLine();
        if (investigate == "y")
        {
            Console.WriteLine(
                "You approach the lockbox and notice it has a small 4 digit padlock. The paper reads VII IX IV III"
            );
            Console.WriteLine("Enter the 4 digit code:");
            string? codeInput = Console.ReadLine();
            if (codeInput != "7943")
            {
                Console.WriteLine("The lock doesn't budge. You decide to move on.");
            }
            else if (rng.NextDouble() < InventoryOfItems.Items[8].FindChance)
            {
                Console.WriteLine($"You open the lockbox and find {Name(8)}.");
                found.Add(InventoryOfItems.Items[8].Title);
            }
            else
            {
                Console.WriteLine(
                    "You open the lockbox with ease, just to find nothing inside.. what a waste of time."
                );
            }
        }
    }
    else
    {
        Console.WriteLine("You hear a loud roar come from the next room over, brace yourself.");
    }
}
void Room8()
{
    Console.WriteLine("There is a lion blocking the way");
    Console.WriteLine("Do you fight? (y/n)");
    string? fight = Console.ReadLine();
    if (fight == "n")
    {
        Console.WriteLine("THE LION GOT YOU!!!!");
        playerHealth = 0;
    }
    else
    {
        Console.WriteLine("How do you fight the lion?");
        Console.WriteLine("1) Burn 2) Chop 3) Distract");
        string? how = Console.ReadLine();
        if (
            (how == "1" && PlayerHas(1))
            || (how == "2" && PlayerHas(7))
            || (how == "3" && PlayerHas(8))
        )
        {
            Console.WriteLine("It works! The lion backs off.");
            Console.WriteLine(
                "You notice a small pressure plate that the lion had hid behind it.. if only you have some kind of weight.."
            );
            if (PlayerHas(4))
            {
                Console.WriteLine(
                    $"You place the weight and a wall opens, you find {Name(9)}.. Take it? Y) Yes N) No"
                );
                string? takeTheIdol = Console.ReadLine();
                if (takeTheIdol.ToUpper() == "Y")
                {
                    Console.WriteLine(
                        "You take it, after all it is what you came here looking for."
                    );
                    found.Add(InventoryOfItems.Items[9].Title);
                }
                else
                {
                    Console.WriteLine("You decide to leave it.");
                }
            }
        }
        else
        {
            Console.WriteLine("You have nothing for that. THE LION GOT YOU!!!!");
            playerHealth = 0;
        }
    }
}

static class InventoryOfItems
{
    public record Item(double FindChance, string Title);

    public static readonly Dictionary<int, Item> Items = new()
    {
        [1] = new(1, "an oil lamp that's very low on fuel"),
        [2] = new(1, "a small silver key"),
        [3] = new(1, "a rusty crowbar"),
        [4] = new(0.25, "a small, 20kg dumbell"),
        [5] = new(0.35, "A paper, it reads 'VII IX IV III'"),
        [6] = new(1, "an old flask with an unknown liquid inside"),
        [7] = new(0.36, "a small hatchet"),
        [8] = new(0.33, "a satchel filled with cured meats"),
        [9] = new(1, "A golden idol, the prize in which you came here for in the first place"),
    };
}
