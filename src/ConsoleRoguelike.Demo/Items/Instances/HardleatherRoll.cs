using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class HardleatherRoll : BaseFabricRoll
{
    public HardleatherRoll(Guid id, ItemCondition condition, ItemQuality quality)
        : base(id, condition, quality, Fabric.Hardleather, 40) { }
}
