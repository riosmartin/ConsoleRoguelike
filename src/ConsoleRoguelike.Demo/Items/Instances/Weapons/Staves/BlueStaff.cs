using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Staves;

public class BlueStaff : BaseStaff
{
    public BlueStaff(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, material, 1.2f, 80, 12)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.BlueSpellpower, 25 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.BlueManaRegeneration, 10 * material.GetMaterialMultiplier()));
    }
}
