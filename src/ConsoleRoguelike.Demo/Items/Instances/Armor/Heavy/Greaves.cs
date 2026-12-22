using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Jewelries;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Heavy;

public class Greaves : BaseHeavyArmor
{
    public Greaves(Guid id, 
                   ItemCondition condition, 
                   ItemQuality quality, 
                   Material material) : base(id, condition, quality, 1.5f, 65, new BodyPart[] { BodyPart.Feet }, material, 8)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.HamstringResistance, 25 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.BleedingResistance, 5 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, -3 * material.GetMaterialMultiplier()));
    }
}