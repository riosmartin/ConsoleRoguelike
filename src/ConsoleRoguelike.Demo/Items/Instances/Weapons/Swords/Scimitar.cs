using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;

public class Scimitar : BaseSword
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public Scimitar(Guid id, 
                    ItemCondition condition, 
                    ItemQuality quality,
                    Material material) : base(id, condition, quality, material, 1.3f, 74, _bodyParts, 34)
    {
        Profile = new WeaponCombatProfile(Accuracy: 8, CriticalChance: 4, CriticalDamage: 10, Penetration: 15, Bleed: 30);
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 4 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Parry, 10 * material.GetMaterialMultiplier()));
    }
}