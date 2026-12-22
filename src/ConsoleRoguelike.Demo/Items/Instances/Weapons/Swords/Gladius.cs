using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;

public class Gladius : BaseSword
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public Gladius(Guid id,
                   ItemCondition condition, 
                   ItemQuality quality,
                   Material material) : base(id, 
                                               condition, 
                                               quality, 
                                               material,
                                               1.2f,
                                               68, 
                                               _bodyParts,
                                               32)
    {
        Profile = new WeaponCombatProfile(Accuracy: 12, CriticalChance: 6, CriticalDamage: 10, Penetration: 28, Bleed: 18);
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 3 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Parry, 12 * material.GetMaterialMultiplier()));
    }
}