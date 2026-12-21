using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Light;

public class Hood : BaseLightArmor
{
    public Hood(Guid id, ItemCondition condition, ItemQuality quality, Fabric fabric)
        : base(id, condition, quality, 0.5f, 44, new[] { BodyPart.Head }, fabric, 4)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.Stealth, 8 * fabric.GetFabricMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 6 * fabric.GetFabricMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.StealthDetection, 4 * fabric.GetFabricMultiplier()));
    }
}
