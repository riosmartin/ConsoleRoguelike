using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Daggers;

public class Rondel : BaseDagger
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public Rondel(Guid id,
                  ItemCondition condition,
                  ItemQuality quality,
                  Material material) : base(id,
                                              condition,
                                              quality,
                                              material,
                                              0.4f,
                                              19,
                                              _bodyParts,
                                              22)
    {
        Profile = new WeaponCombatProfile(Accuracy: 12, CriticalChance: 6, CriticalDamage: 15, Penetration: 18, Bleed: 42);
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 3 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Parry, 5 * material.GetMaterialMultiplier()));
    }
}