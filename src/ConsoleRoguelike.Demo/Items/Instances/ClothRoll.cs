using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class ClothRoll : BaseFabricRoll
{
    public ClothRoll(Guid id, ItemCondition condition, ItemQuality quality)
        : base(id, condition, quality, Fabric.Cloth, 12) { }
}
