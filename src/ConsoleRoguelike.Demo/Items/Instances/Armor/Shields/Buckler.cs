using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Shields;

public class Buckler : BaseShield
{
    public Buckler(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, material, 0.7f, 70, 2, 45, 40, -10)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 8 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.MeleeCrit, 6 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.MeleeHit, 4 * material.GetMaterialMultiplier()));
    }
}
