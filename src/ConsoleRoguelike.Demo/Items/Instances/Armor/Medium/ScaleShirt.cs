using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Medium;

public class ScaleShirt : BaseMediumArmor
{
    public ScaleShirt(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, 2.2f, 116, new[] { BodyPart.Chest }, material, 16)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 5 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.StaggerResistance, 15 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.BleedingResistance, 8 * material.GetMaterialMultiplier()));
    }
}
