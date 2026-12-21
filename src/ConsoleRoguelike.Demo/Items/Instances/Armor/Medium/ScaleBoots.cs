using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Medium;

public class ScaleBoots : BaseMediumArmor
{
    public ScaleBoots(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, 1f, 56, new[] { BodyPart.Feet }, material, 6)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 3 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.StaggerResistance, 10 * material.GetMaterialMultiplier()));
    }
}
