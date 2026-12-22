using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;

public class GreatSword : BaseSword
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand };
    public override bool IsTwoHanded => true;

    public GreatSword(Guid id,
                      ItemCondition condition, 
                      ItemQuality quality,
                      Material material) : base(id, 
                                                  condition,
                                                  quality,
                                                  material,
                                                  2.4f,
                                                  142,
                                                  _bodyParts,
                                                  72)
    {
        Profile = new WeaponCombatProfile(Accuracy: 6, CriticalChance: 5, CriticalDamage: 10, Penetration: 25, Bleed: 20);
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 2 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Parry, 12 * material.GetMaterialMultiplier()));
    }
}