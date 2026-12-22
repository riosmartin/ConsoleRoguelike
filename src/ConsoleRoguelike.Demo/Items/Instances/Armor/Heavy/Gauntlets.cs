using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Jewelries;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Heavy;

public class Gauntlets : BaseHeavyArmor
{
    public Gauntlets(Guid id, 
                     ItemCondition condition, 
                     ItemQuality quality, 
                     Material material) : base(id, condition, quality, 1.5f, 65, new BodyPart[] { BodyPart.Hands }, material, 8)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.StaggerResistance, 10 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.MeleeHit, 4 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, -2 * material.GetMaterialMultiplier()));
    }
}