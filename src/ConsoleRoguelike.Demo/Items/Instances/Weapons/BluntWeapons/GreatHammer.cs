using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.BluntWeapons;

public class GreatHammer : BaseBluntWeapon
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand };
    public override bool IsTwoHanded => true;

    public GreatHammer(Guid id,
                       ItemCondition condition,
                       ItemQuality quality, 
                       Material material) : base(id,
                                                   condition,
                                                   quality,
                                                   material,
                                                   3f,
                                                   186,
                                                   _bodyParts,
                                                   86)
    {
        Profile = new WeaponCombatProfile(Accuracy: 3, CriticalChance: 4, CriticalDamage: 10, Penetration: 55, Stun: 15, Stagger: 20);
    }
}