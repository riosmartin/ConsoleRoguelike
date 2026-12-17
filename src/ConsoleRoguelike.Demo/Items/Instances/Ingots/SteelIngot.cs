using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Ingots;

public class SteelIngot : BaseMetalIngot
{
    public SteelIngot(Guid id,
                      ItemCondition condition,
                      ItemQuality quality) : base(id, condition, quality, 30, Material.Steel)
    {

    }
}
