
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.GameRules.Items.Blueprints;

public class BlueprintExecutor
{
    public ItemBlueprint Blueprint { get; }
    public float Chance { get; }
    public int MinAmount { get; }
    public int MaxAmount { get; }

    public BlueprintExecutor(ItemBlueprint blueprint, float chance) : this(blueprint, chance, 1, 1)
    {   

    }

    public BlueprintExecutor(ItemBlueprint blueprint, float chance, int minAmount, int maxAmount)
    {
        Blueprint = blueprint ?? throw new ArgumentNullException(nameof(blueprint));
        Chance = chance;
        MinAmount = minAmount;
        MaxAmount = maxAmount;
    }

    public List<Item> Execute(World world)
    {
        List<Item> items = new List<Item>();
        int itemCount = Rng.Int(MinAmount, MaxAmount);
        if (Rng.Float(0, 100) < Chance) 
        {
            for (int i = 0; i < itemCount; i++)
            {
                items.Add(Blueprint.Build(world));
            }
        }

        return items;
    }
}

