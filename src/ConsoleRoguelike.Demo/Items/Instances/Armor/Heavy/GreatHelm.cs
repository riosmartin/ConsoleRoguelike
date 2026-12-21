using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Heavy;

public class GreatHelm : BaseHeavyArmor
{
    public GreatHelm(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, 3.4f, 128, new[] { BodyPart.Head }, material, 18)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.CriticalProtection, 8 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, -5 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.VisionRange, -1 * material.GetMaterialMultiplier()));
    }
}
