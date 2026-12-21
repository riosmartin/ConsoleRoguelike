using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Crossbows;

public class LeverCrossbow : BaseCrossbow
{
    public LeverCrossbow(Guid id,
                         ItemCondition condition,
                         ItemQuality quality,
                         Material material) : base(id,
                                                     condition,
                                                     quality,
                                                     material,
                                                     2.7f,
                                                     120,
                                                     82,
                                                8)
    {
        Profile = new WeaponCombatProfile(Accuracy: 7, CriticalChance: 5, CriticalDamage: 10, Penetration: 40, Bleed: 30);
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 2 * material.GetMaterialMultiplier()));
    }
}
