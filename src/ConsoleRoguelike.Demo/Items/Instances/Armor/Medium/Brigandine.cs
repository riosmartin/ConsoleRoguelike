using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Medium;

public class Brigandine : BaseMediumArmor
{
    public Brigandine(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, 3.1f, 164, new[] { BodyPart.Chest }, material, 24)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.StaggerResistance, 8 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, -2 * material.GetMaterialMultiplier()));
    }
}
