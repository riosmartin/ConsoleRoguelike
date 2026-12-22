using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Medium;

public class SplintedLeggings : BaseMediumArmor
{
    public SplintedLeggings(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, 2.2f, 116, new[] { BodyPart.Legs }, material, 16)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.StaggerResistance, 8 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, -1 * material.GetMaterialMultiplier()));
    }
}
