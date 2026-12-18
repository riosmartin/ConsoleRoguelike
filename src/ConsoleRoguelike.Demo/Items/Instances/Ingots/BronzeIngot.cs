using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Ingots;

public class BronzeIngot : BaseMetalIngot
{
    public BronzeIngot(Guid id, ItemCondition condition, ItemQuality quality)
        : base(id, condition, quality, 15, Material.Bronze)
    {
    }
}
