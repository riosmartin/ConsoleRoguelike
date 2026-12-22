using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class LeatherRoll : BaseFabricRoll
{
    public LeatherRoll(Guid id, ItemCondition condition, ItemQuality quality)
        : base(id, condition, quality, Fabric.Leather, 20) { }
}
