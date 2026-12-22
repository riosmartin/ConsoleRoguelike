using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Light;

public class Coif : BaseLightArmor
{
    public Coif(Guid id, 
                ItemCondition condition, 
                ItemQuality quality, 
                Fabric fabric) : base(id, condition, quality, 0.5f, 50, new BodyPart[] { BodyPart.Head }, fabric, 6)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.StealthDetection, 6 * fabric.GetFabricMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 5 * fabric.GetFabricMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.MagicalResistance, 4 * fabric.GetFabricMultiplier()));
    }
}