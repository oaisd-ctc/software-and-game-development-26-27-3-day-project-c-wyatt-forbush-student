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

        if (item.Key == "Room 6")
        {
            flaskLiquid = liquids[rng.Next(liquids.Length)];
        }
    }
}

Console.WriteLine(found.Count > 0
    ? $"You found: {string.Join(", ", found)}"
    : "You found nothing.");

if (flaskLiquid != null)
{
    Console.WriteLine($"{flaskLiquid}.");
}
    static class InventoryOfItems
{
    public record Item(int Value, double FindChance, string Title);
    public static readonly Dictionary<string, Item> Items = new()
    {
        ["Room 1"] = new(1, 0.25, "A paper, it reads 'VII IX IV III'"),
        ["Room 2"] = new(2, 1, "a small silver key"),
        ["Room 3"] = new(3, 1, "a rusty crowbar"),
        ["Room 4"] = new(4, 0.25, "a small, 20kg dumbell"),
        ["Room 5"] = new(5, 1, "an oil lamp that's very low on fuel"),
        ["Room 6"] = new(6, 1, "an old flask with an unknown liquid inside"),
        ["Room 7"] = new(7, .25, "a small hatchet"),
        ["room 8"] = new(8, .25, "a satchel filled with cured meats"),
    };

}

