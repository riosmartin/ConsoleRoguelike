using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.BluntWeapons;

public class GreatFlail : BaseBluntWeapon
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand };
    public override bool IsTwoHanded => true;

    public GreatFlail(Guid id,
                      ItemCondition condition,
                      ItemQuality quality,
                      Material material) : base(id,
                                                  condition,
                                                  quality,
                                                  material,
                                                  4.2f,
                                                  271,
                                                  _bodyParts,
                                                  94)
    {
        Profile = new WeaponCombatProfile(Accuracy: -10, CriticalDamage: 5, Penetration: 40, Stun: 5, Stagger: 10);
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, -3 * material.GetMaterialMultiplier()));
    }
}