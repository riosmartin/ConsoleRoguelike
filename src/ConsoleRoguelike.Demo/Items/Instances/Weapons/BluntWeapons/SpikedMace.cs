using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.BluntWeapons;

public class SpikedMace : BaseBluntWeapon
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public SpikedMace(Guid id,
                      ItemCondition condition,
                      ItemQuality quality,
                      Material material) : base(id,
                                                  condition,
                                                  quality,
                                                  material,
                                                  1.4f,
                                                  83,
                                                  _bodyParts,
                                                  42)
    {
        Profile = new WeaponCombatProfile(Accuracy: 5, CriticalChance: 4, CriticalDamage: 5, Penetration: 52, Stun: 8, Stagger: 15);
    }
}