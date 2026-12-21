using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Heavy;

public class MittenGauntlets : BaseHeavyArmor
{
    public MittenGauntlets(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, 1.4f, 56, new[] { BodyPart.Hands }, material, 6)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.StaggerResistance, 15 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.MeleeHit, 6 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, -1 * material.GetMaterialMultiplier()));
    }
}
