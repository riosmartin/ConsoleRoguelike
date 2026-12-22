using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Light;

public class Pants : BaseLightArmor
{
    public Pants(Guid id, 
                 ItemCondition condition, 
                 ItemQuality quality, 
                 Fabric fabric) : base(id, condition, quality, 1.5f, 75, new BodyPart[] { BodyPart.Legs }, fabric, 9)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 6 * fabric.GetFabricMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.PhantasmalResistance, 5 * fabric.GetFabricMultiplier()));
    }
}