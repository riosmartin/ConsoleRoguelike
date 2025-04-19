using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items;

public abstract class BaseStaff : BaseMeleeWeapon
{
    public BaseStaff(Guid id, 
                     ItemCondition condition, 
                     ItemQuality quality, 
                     float weight,
                     int baseValue,
                     int baseSpCost,
                     int meleeDamage) : base(id, 
                                             ItemCategory.WeaponBlunt, 
                                             condition, 
                                             quality, 
                                             weight, 
                                             baseValue, 
                                             new BodyPart[] { BodyPart.MainHand }, 
                                             baseSpCost, 
                                             meleeDamage,
                                             null,
                                             CharacterSkill.BluntWeapons)
    {

    }

}