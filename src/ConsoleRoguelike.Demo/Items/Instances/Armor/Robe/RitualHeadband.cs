using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Robe;

public class RitualHeadband : BaseRobeArmor
{
    public RitualHeadband(Guid id, ItemCondition condition, ItemQuality quality, Fabric fabric)
        : base(id, condition, quality, 0.2f, 26, new[] { BodyPart.Head }, fabric, 1)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.ManaRegeneration, 30 * fabric.GetFabricMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Spellpower, 8 * fabric.GetFabricMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.MagicalResistance, 5 * fabric.GetFabricMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.PhantasmalResistance, 5 * fabric.GetFabricMultiplier()));
    }
}
