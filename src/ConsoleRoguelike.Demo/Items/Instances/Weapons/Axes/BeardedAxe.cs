using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Axes;

public class BeardedAxe : BaseAxe
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public BeardedAxe(Guid id, 
                      ItemCondition condition, 
                      ItemQuality quality,
                      Material material) : base(id,
                                                  condition, 
                                                  quality, 
                                                  material,
                                                  1.3f,
                                                  75,
                                                  _bodyParts,
                                                  36)
    {
        Profile = new WeaponCombatProfile(Accuracy: 7, CriticalChance: 4, CriticalDamage: 5, Penetration: 42, Bleed: 15, Stagger: 18);
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 2 * material.GetMaterialMultiplier()));
    }
}