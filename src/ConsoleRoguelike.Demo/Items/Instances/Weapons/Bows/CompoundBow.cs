using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Bows;

public class CompoundBow : BaseBow
{
    public CompoundBow(Guid id, 
                       ItemCondition condition, 
                       ItemQuality quality,
                       Material material) : base(id,
                                                   condition, 
                                                   quality,
                                                   material,
                                                   2.2f,
                                                   96,
                                                   52,
                                                10)
    {
        Profile = new WeaponCombatProfile(Accuracy: -5, CriticalChance: 2, Penetration: 15, Bleed: 10, Hamstring: 8);
    }
}
