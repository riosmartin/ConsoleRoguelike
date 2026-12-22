using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Axes;

public class LochaberAxe : BaseAxe
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand };
    public override bool IsTwoHanded => true;

    public LochaberAxe(Guid id, 
                       ItemCondition condition, 
                       ItemQuality quality,
                       Material material) : base(id,
                                                   condition, 
                                                   quality, 
                                                   material,
                                                   2.7f,
                                                   162,
                                                   _bodyParts,
                                                   78)
    {
        Profile = new WeaponCombatProfile(Accuracy: 5, CriticalChance: 4, CriticalDamage: 10, Penetration: 36, Bleed: 18, Stagger: 24);
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 2 * material.GetMaterialMultiplier()));
    }
}