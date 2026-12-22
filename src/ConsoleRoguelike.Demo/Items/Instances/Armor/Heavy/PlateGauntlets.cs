using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Heavy;

public class PlateGauntlets : BaseHeavyArmor
{
    public PlateGauntlets(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, 2f, 80, new[] { BodyPart.Hands }, material, 10)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.MeleeHit, 4 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, -3 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.RangedHit, -4 * material.GetMaterialMultiplier()));
    }
}
