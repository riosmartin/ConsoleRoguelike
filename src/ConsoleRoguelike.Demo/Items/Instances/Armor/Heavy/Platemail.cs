using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Jewelries;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Heavy;

public class Platemail : BaseHeavyArmor
{
    public Platemail(Guid id, 
                     ItemCondition condition, 
                     ItemQuality quality, 
                     Material material) : base(id, condition, quality, 6, 250, new BodyPart[] { BodyPart.Chest }, material, 30)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.CriticalProtection, 20 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.BleedingResistance, 12 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, -6 * material.GetMaterialMultiplier()));
    }
}