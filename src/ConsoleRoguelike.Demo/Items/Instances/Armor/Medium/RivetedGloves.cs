using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Medium;

public class RivetedGloves : BaseMediumArmor
{
    public RivetedGloves(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, 1.2f, 68, new[] { BodyPart.Hands }, material, 8)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.MeleeHit, 3 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, -1 * material.GetMaterialMultiplier()));
    }
}
