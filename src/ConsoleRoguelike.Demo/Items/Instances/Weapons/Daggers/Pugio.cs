using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Daggers;

public class Pugio : BaseDagger
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public Pugio(Guid id,
                 ItemCondition condition,
                 ItemQuality quality,
                 Material material) : base(id,
                                             condition,
                                             quality,
                                             material,
                                             0.55f,
                                             27,
                                             _bodyParts,
                                             24)
    {
        Profile = new WeaponCombatProfile(Accuracy: 12, CriticalChance: 8, CriticalDamage: 10, Penetration: 6, Bleed: 35);
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 4 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Parry, 4 * material.GetMaterialMultiplier()));
    }
}