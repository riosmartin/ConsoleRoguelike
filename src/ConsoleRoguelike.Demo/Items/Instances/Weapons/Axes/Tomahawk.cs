using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Axes;

public class Tomahawk : BaseAxe
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public Tomahawk(Guid id, 
                    ItemCondition condition, 
                    ItemQuality quality,
                    Material material) : base(id,
                                                condition, 
                                                quality, 
                                                material,
                                                0.9f,
                                                50, 
                                                _bodyParts,
                                                30)
    {
        Profile = new WeaponCombatProfile(Accuracy: 15, CriticalChance: 8, CriticalDamage: 15, Penetration: 32, Bleed: 25, Stagger: 18);
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 6 * material.GetMaterialMultiplier()));
    }
}