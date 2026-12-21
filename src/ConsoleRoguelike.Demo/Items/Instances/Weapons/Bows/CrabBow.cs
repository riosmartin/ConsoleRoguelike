using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Bows;

public class CrabBow : BaseBow
{
    public CrabBow(Guid id, 
                   ItemCondition condition, 
                   ItemQuality quality,
                   Material material) : base(id,
                                               condition, 
                                               quality,
                                               material,
                                               1.6f,
                                               69,
                                               49,
                                                9)
    {
        Profile = new WeaponCombatProfile(Accuracy: 3, CriticalChance: 3, CriticalDamage: 5, Penetration: 18, Bleed: 12, Hamstring: 20);
    }
}
