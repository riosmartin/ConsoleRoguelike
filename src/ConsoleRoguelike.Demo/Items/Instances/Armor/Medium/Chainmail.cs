using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Medium;

public class Chainmail : BaseMediumArmor
{
    public Chainmail(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, 2.6f, 140, new[] { BodyPart.Chest }, material, 20)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.BleedingResistance, 20 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.CriticalProtection, 8 * material.GetMaterialMultiplier()));
    }
}
