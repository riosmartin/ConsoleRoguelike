using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Heavy;

public class PlateLegguards : BaseHeavyArmor
{
    public PlateLegguards(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, 4.4f, 164, new[] { BodyPart.Legs }, material, 24)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.HamstringResistance, 10 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, -6 * material.GetMaterialMultiplier()));
    }
}
