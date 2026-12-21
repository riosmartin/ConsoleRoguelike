using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Medium;

public class MailLeggings : BaseMediumArmor
{
    public MailLeggings(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, 1.4f, 80, new[] { BodyPart.Legs }, material, 10)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 5 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.BleedingResistance, 15 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.HamstringResistance, 10 * material.GetMaterialMultiplier()));
    }
}
