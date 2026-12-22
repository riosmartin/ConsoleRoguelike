using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Medium;

public class Spangenhelm : BaseMediumArmor
{
    public Spangenhelm(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, 1.4f, 80, new[] { BodyPart.Head }, material, 10)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.CriticalProtection, 12 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.StunResistance, 10 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 1 * material.GetMaterialMultiplier()));
    }
}
