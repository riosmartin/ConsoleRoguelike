using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Weapons;

public abstract class BaseBluntWeapon : BaseMeleeWeapon
{
    public BaseBluntWeapon(Guid id, 
                           ItemCondition condition, 
                           ItemQuality quality, 
                           Material material,
                           float weight,
                           int baseValue,
                           BodyPart[] bodyParts,
                           int meleeDamage) : base(id, 
                                                   ItemCategory.WeaponBlunt, 
                                                   condition, 
                                                   quality,
                                                   material,
                                                   weight, 
                                                   baseValue, 
                                                   bodyParts, 
                                                   meleeDamage,
                                                   null,
                                                   CharacterSkill.BluntWeapons)
    {

    }

}