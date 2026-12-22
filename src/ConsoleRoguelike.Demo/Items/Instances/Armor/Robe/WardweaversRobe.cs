using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Robe;

public class WardweaversRobe : BaseRobeArmor
{
    public WardweaversRobe(Guid id, ItemCondition condition, ItemQuality quality, Fabric fabric)
        : base(id, condition, quality, 0.5f, 44, new[] { BodyPart.Chest }, fabric, 4)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.ManaRegeneration, 35 * fabric.GetFabricMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Spellpower, 6 * fabric.GetFabricMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.MagicalResistance, 18 * fabric.GetFabricMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.PhantasmalResistance, 10 * fabric.GetFabricMultiplier()));
    }
}
