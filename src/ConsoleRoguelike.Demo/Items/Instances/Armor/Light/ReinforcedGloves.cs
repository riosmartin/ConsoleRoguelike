using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Light;

public class ReinforcedGloves : BaseLightArmor
{
    public ReinforcedGloves(Guid id, ItemCondition condition, ItemQuality quality, Fabric fabric)
        : base(id, condition, quality, 0.6f, 56, new[] { BodyPart.Hands }, fabric, 6)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.MeleeHit, 4 * fabric.GetFabricMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.RangedHit, 2 * fabric.GetFabricMultiplier()));
    }
}
