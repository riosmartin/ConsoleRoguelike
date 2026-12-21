using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Light;

public class FingerlessGloves : BaseLightArmor
{
    public FingerlessGloves(Guid id, ItemCondition condition, ItemQuality quality, Fabric fabric)
        : base(id, condition, quality, 0.3f, 32, new[] { BodyPart.Hands }, fabric, 2)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.RangedHit, 7 * fabric.GetFabricMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.MeleeCrit, 6 * fabric.GetFabricMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 3 * fabric.GetFabricMultiplier()));
    }
}
