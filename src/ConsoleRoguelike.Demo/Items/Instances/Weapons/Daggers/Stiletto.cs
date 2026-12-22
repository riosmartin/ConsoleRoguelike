using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Daggers;

public class Stiletto : BaseDagger
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public Stiletto(Guid id,
                    ItemCondition condition,
                    ItemQuality quality,
                    Material material) : base(id,
                                                condition,
                                                quality,
                                                material,
                                                0.25f,
                                                12,
                                                _bodyParts,
                                                20)
    {
        Profile = new WeaponCombatProfile(Accuracy: 16, CriticalChance: 12, CriticalDamage: 25, Penetration: 5, Bleed: 45);
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 5 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Parry, 6 * material.GetMaterialMultiplier()));
    }
}