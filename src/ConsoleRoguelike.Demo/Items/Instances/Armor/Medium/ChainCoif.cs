using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Medium;

public class ChainCoif : BaseMediumArmor
{
    public ChainCoif(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, 1.7f, 92, new[] { BodyPart.Head }, material, 12)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.BleedingResistance, 10 * material.GetMaterialMultiplier()));
    }
}
