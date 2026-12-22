using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Light;

public class PaddedCap : BaseLightArmor
{
    public PaddedCap(Guid id, ItemCondition condition, ItemQuality quality, Fabric fabric)
        : base(id, condition, quality, 0.8f, 68, new[] { BodyPart.Head }, fabric, 8)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 3 * fabric.GetFabricMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.StunResistance, 8 * fabric.GetFabricMultiplier()));
    }
}
