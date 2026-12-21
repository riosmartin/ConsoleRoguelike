using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Heavy;

public class Breastplate : BaseHeavyArmor
{
    public Breastplate(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, 4.4f, 164, new[] { BodyPart.Chest }, material, 24)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.BleedingResistance, 25 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.StaggerResistance, 15 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, -4 * material.GetMaterialMultiplier()));
    }
}
