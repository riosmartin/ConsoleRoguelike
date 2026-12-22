using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Heavy;

public class PlateBoots : BaseHeavyArmor
{
    public PlateBoots(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, 2f, 80, new[] { BodyPart.Feet }, material, 10)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.HamstringResistance, 12 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, -5 * material.GetMaterialMultiplier()));
    }
}
