using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class MagicLeatherRoll : BaseFabricRoll
{
    public MagicLeatherRoll(Guid id, ItemCondition condition, ItemQuality quality)
        : base(id, condition, quality, Fabric.MagicLeather, 160) { }
}
