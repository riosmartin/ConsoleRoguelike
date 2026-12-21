using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Armors;

public abstract class BaseRobeArmor : BaseLightArmor
{
    protected BaseRobeArmor(Guid id, ItemCondition condition, ItemQuality quality, float weight,
        int baseValue, BodyPart[] bodyParts, Fabric material, int physicalResistance)
        : base(id, condition, quality, weight, baseValue, bodyParts, material, physicalResistance, ItemCategory.ArmorRobe)
    {
    }
}
