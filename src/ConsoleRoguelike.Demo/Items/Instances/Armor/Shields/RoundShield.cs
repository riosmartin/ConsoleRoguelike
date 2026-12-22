using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Shields;

public class RoundShield : BaseShield
{
    public RoundShield(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, material, 1.4f, 100, 4, 40, 55, 0)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 4 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.StunResistance, 15 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.StaggerResistance, 15 * material.GetMaterialMultiplier()));
    }
}
