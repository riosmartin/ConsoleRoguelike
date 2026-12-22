using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class ElegantLeatherRoll : BaseFabricRoll
{
    public ElegantLeatherRoll(Guid id, ItemCondition condition, ItemQuality quality)
        : base(id, condition, quality, Fabric.ElegantLeather, 80) { }
}
