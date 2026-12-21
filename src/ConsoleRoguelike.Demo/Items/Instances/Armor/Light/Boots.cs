using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Light;

public class Boots : BaseLightArmor
{
    public Boots(Guid id, 
                 ItemCondition condition, 
                 ItemQuality quality, 
                 Fabric fabric) : base(id, condition, quality, 0.5f, 25, new BodyPart[] { BodyPart.Feet }, fabric, 4)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 7 * fabric.GetFabricMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Stealth, 4 * fabric.GetFabricMultiplier()));
    }
}