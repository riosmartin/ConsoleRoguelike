using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Armors;

public abstract class BaseMediumArmor : BaseHeavyArmor
{
    protected BaseMediumArmor(Guid id, ItemCondition condition, ItemQuality quality, float weight,
        int baseValue, BodyPart[] bodyParts, Material material, int physicalResistance)
        : base(id, condition, quality, weight, baseValue, bodyParts, material, physicalResistance, ItemCategory.ArmorMedium)
    {
    }
}
