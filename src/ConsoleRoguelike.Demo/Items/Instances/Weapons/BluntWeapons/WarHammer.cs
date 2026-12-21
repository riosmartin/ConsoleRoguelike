using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.BluntWeapons;

public class WarHammer : BaseBluntWeapon
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public WarHammer(Guid id,
                     ItemCondition condition,
                     ItemQuality quality,
                     Material material) : base(id,
                                                 condition,
                                                 quality,
                                                 material,
                                                 1.6f,
                                                 95,
                                                 _bodyParts,
                                                 45)
    {
        Profile = new WeaponCombatProfile(Accuracy: -5, CriticalChance: 2, CriticalDamage: 10, Penetration: 46, Stun: 6, Stagger: 10);
    }
}