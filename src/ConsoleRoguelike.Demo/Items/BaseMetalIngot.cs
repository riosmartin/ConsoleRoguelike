using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items;

/// <summary>
/// Metal to forge with. What is forged takes its metal. It isn't <see cref="MadeOfMaterial"/>, as blueprints would make wooden ones.
/// </summary>
public abstract class BaseMetalIngot : BaseItem
{
    public Material Metal { get; }

    public BaseMetalIngot(Guid id,
                          ItemCondition condition,
                          ItemQuality quality,
                          int baseValue,
                          Material metal) : base(id, ItemCategory.Misc, condition, quality, 1f, baseValue)
    {
        Metal = metal;
    }
}
