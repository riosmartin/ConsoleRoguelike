using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Medium;

public class NasalHelm : BaseMediumArmor
{
    public NasalHelm(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, 1.2f, 68, new[] { BodyPart.Head }, material, 8)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.StealthDetection, 8 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 5 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.StaggerResistance, 12 * material.GetMaterialMultiplier()));
    }
}
