using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Medium;

public class MailGloves : BaseMediumArmor
{
    public MailGloves(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, 0.7f, 44, new[] { BodyPart.Hands }, material, 4)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.MeleeHit, 5 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.RangedHit, 4 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 3 * material.GetMaterialMultiplier()));
    }
}
