using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Heavy;

public class FullPlate : BaseHeavyArmor
{
    public FullPlate(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, 6.5f, 236, new[] { BodyPart.Chest }, material, 36)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.BleedingResistance, 8 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, -10 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Stealth, -4 * material.GetMaterialMultiplier()));
    }
}
