using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Ingots;

public class VolcaniteIngot : BaseMetalIngot
{
    public VolcaniteIngot(Guid id, ItemCondition condition, ItemQuality quality)
        : base(id, condition, quality, 120, Material.Volcanite) { }
}
