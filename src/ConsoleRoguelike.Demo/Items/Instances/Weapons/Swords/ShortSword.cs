using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;

public class ShortSword : BaseSword
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public ShortSword(Guid id, 
                      ItemCondition condition, 
                      ItemQuality quality,
                      Material material) : base(id, 
                                                  condition, 
                                                  quality, 
                                                  material,
                                                  1.1f, 
                                                  61, 
                                                  _bodyParts,
                                                  30)
    {
        Profile = new WeaponCombatProfile(Accuracy: 15, CriticalChance: 8, CriticalDamage: 15, Penetration: 20, Bleed: 22);
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 6 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Parry, 16 * material.GetMaterialMultiplier()));
    }
}