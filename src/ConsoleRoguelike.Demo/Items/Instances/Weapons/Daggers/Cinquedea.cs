using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Daggers;

public class Cinquedea : BaseDagger
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public Cinquedea(Guid id,
                     ItemCondition condition,
                     ItemQuality quality,
                     Material material) : base(id,
                                                 condition,
                                                 quality,
                                                 material,
                                                 0.75f,
                                                 39,
                                                 _bodyParts,
                                                 26)
    {
        Profile = new WeaponCombatProfile(Accuracy: 4, CriticalChance: 3, CriticalDamage: 5, Penetration: 4, Bleed: 45);
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 2 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Parry, 2 * material.GetMaterialMultiplier()));
    }
}