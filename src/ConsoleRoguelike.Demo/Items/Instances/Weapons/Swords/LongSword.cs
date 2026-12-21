using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;

public class LongSword : BaseSword
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };
    public LongSword(Guid id,
                     ItemCondition condition,
                     ItemQuality quality,
                     Material material) : base(id,
                                                 condition,
                                                 quality,
                                                 material,
                                                 1.6f,
                                                 94,
                                                 _bodyParts,
                                                 38)
    {
        Profile = new WeaponCombatProfile(CriticalChance: 2, Penetration: 16, Bleed: 12);
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 2 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Parry, 12 * material.GetMaterialMultiplier()));
    }

}