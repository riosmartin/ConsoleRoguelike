using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Staves;

public class PrismaticStaff : BaseStaff
{
    public PrismaticStaff(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, material, 1.2f, 80, 12)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.Spellpower, 12.5f * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.ManaRegeneration, 5 * material.GetMaterialMultiplier()));
    }
}
