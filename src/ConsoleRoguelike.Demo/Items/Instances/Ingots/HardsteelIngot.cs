using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Ingots;

public class HardsteelIngot : BaseMetalIngot
{
    public HardsteelIngot(Guid id, ItemCondition condition, ItemQuality quality)
        : base(id, condition, quality, 60, Material.Hardsteel) { }
}
