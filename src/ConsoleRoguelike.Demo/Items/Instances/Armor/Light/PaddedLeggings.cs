using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Light;

public class PaddedLeggings : BaseLightArmor
{
    public PaddedLeggings(Guid id, ItemCondition condition, ItemQuality quality, Fabric fabric)
        : base(id, condition, quality, 1.1f, 92, new[] { BodyPart.Legs }, fabric, 12)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 3 * fabric.GetFabricMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.BleedingResistance, 8 * fabric.GetFabricMultiplier()));
    }
}
