using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Crossbows;

public class LightCrossbow : BaseCrossbow
{
    public LightCrossbow(Guid id,
                         ItemCondition condition,
                         ItemQuality quality,
                         Material material) : base(id,
                                                     condition,
                                                     quality,
                                                     material,
                                                     2.1f,
                                                     91,
                                                     74,
                                                8)
    {
        Profile = new WeaponCombatProfile(Accuracy: 12, CriticalChance: 8, CriticalDamage: 20, Penetration: 38, Bleed: 35);
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 3 * material.GetMaterialMultiplier()));
    }
}
