using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.GameRules.Items.Blueprints;

public class GoldPouchBlueprint : ItemBlueprint
{
    public int MinGold { get; }
    public int MaxGold { get; }

    public GoldPouchBlueprint(int minGold, int maxGold)
    {
        MinGold = minGold;
        MaxGold = maxGold;
    }

    public Item Build(World world)
    {
        return new GoldPouch(Guid.NewGuid(), Rng.Int(MinGold, MaxGold));
    }
}

