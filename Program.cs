











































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

Console.WriteLine(found.Count > 0
    ? $"You found: {string.Join(", ", found)}"
    : "You found nothing.");

if (flaskLiquid != null)
{
    Console.WriteLine($"{flaskLiquid}.");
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