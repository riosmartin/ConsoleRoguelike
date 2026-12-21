using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Crossbows;

public class WindlassCrossbow : BaseCrossbow
{
    public WindlassCrossbow(Guid id,
                            ItemCondition condition,
                            ItemQuality quality,
                            Material material) : base(id,
                                                        condition,
                                                        quality,
                                                        material,
                                                        4.5f,
                                                        204,
                                                        90,
                                                9)
    {
        Profile = new WeaponCombatProfile(Accuracy: 3, CriticalChance: 3, CriticalDamage: 5, Penetration: 32, Bleed: 25);
    }
}
