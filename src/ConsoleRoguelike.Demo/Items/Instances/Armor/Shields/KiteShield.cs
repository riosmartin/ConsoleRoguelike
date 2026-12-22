using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Shields;

public class KiteShield : BaseShield
{
    public KiteShield(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, material, 2.4f, 140, 6, 35, 70, 15)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.CriticalProtection, 8 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, -3 * material.GetMaterialMultiplier()));
    }
}
