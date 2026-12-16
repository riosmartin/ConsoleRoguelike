using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Weapons;

public abstract class BaseSword : BaseMeleeWeapon
{
    public BaseSword(Guid id, 
                     ItemCondition condition, 
                     ItemQuality quality,
                     Material material,
                     float weight,
                     int baseValue,
                     BodyPart[] bodyParts,
                     int meleeDamage) : base(id, 
                                             ItemCategory.WeaponSword, 
                                             condition, 
                                             quality, 
                                             material,
                                             weight, 
                                             baseValue, 
                                             bodyParts, 
                                             meleeDamage,
                                             null,
                                             CharacterSkill.Swords)
    {

    }

}