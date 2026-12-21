using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Heavy;

public class OpenFacedHelmet : BaseHeavyArmor
{
    public OpenFacedHelmet(Guid id, ItemCondition condition, ItemQuality quality, Material material)
        : base(id, condition, quality, 2.4f, 92, new[] { BodyPart.Head }, material, 12)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.StunResistance, 25 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.StealthDetection, 6 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, -2 * material.GetMaterialMultiplier()));
    }
}
