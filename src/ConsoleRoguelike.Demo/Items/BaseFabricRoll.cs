using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items;

public abstract class BaseFabricRoll : BaseItem
{
    public Fabric Fabric { get; }

    protected BaseFabricRoll(Guid id, ItemCondition condition, ItemQuality quality, Fabric fabric, int value)
        : base(id, ItemCategory.Misc, condition, quality, 1f, value)
    {
        Fabric = fabric;
    }
}
