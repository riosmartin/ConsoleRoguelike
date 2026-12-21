using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Shields;

public class TowerShield : BaseShield
{
    public TowerShield(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, material, 4f, 200, 10, 30, 85, 0)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, -8 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.MeleeHit, -5 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.RangedHit, -5 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.VisionRange, -1 * material.GetMaterialMultiplier()));
    }
}
