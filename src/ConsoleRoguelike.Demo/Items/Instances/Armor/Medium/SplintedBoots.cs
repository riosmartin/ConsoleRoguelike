using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Medium;

public class SplintedBoots : BaseMediumArmor
{
    public SplintedBoots(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, 1.2f, 68, new[] { BodyPart.Feet }, material, 8)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.HamstringResistance, 8 * material.GetMaterialMultiplier()));
    }
}
