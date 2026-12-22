using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Medium;

public class MailBoots : BaseMediumArmor
{
    public MailBoots(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, 0.7f, 44, new[] { BodyPart.Feet }, material, 4)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 5 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.HamstringResistance, 15 * material.GetMaterialMultiplier()));
    }
}
