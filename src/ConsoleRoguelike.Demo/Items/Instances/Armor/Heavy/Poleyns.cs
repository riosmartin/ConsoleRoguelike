using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Heavy;

public class Poleyns : BaseHeavyArmor
{
    public Poleyns(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, 3.1f, 116, new[] { BodyPart.Legs }, material, 16)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.HamstringResistance, 30 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.StaggerResistance, 12 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, -2 * material.GetMaterialMultiplier()));
    }
}
