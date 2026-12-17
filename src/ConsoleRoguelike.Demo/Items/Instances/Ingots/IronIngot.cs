using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Ingots;

public class IronIngot : BaseMetalIngot
{
    public IronIngot(Guid id,
                     ItemCondition condition,
                     ItemQuality quality) : base(id, condition, quality, 20, Material.Iron)
    {

    }
}
