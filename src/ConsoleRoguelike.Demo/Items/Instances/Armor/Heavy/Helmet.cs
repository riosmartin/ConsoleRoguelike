using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Jewelries;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Heavy;

public class Helmet : BaseHeavyArmor
{
    public Helmet(Guid id, 
                  ItemCondition condition, 
                  ItemQuality quality, 
                  Material material) : base(id, condition, quality, 1.5f, 125, new BodyPart[] { BodyPart.Head }, material, 15)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.CriticalProtection, 25 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.StunResistance, 15 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, -3 * material.GetMaterialMultiplier()));
    }
}