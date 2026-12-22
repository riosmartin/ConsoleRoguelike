using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Medium;

public class ScaleGloves : BaseMediumArmor
{
    public ScaleGloves(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, 1f, 56, new[] { BodyPart.Hands }, material, 6)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.MeleeCrit, 4 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.BleedingResistance, 8 * material.GetMaterialMultiplier()));
    }
}
