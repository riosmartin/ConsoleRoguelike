using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items;

public abstract class BaseCrossbow : BaseRangedWeapon
{
    public BaseCrossbow(Guid id, 
                        ItemCondition condition, 
                        ItemQuality quality, 
                        float weight,
                        int baseValue,
                        int baseSpCost,
                        int baseRangedDamage,
                        int baseRange) : base(id, 
                                              ItemCategory.WeaponCrossbow, 
                                              condition, 
                                              quality, 
                                              weight, 
                                              baseValue, 
                                              new BodyPart[] { BodyPart.MainHand}, 
                                              baseSpCost,
                                              baseRange,
                                              baseRangedDamage,
                                              null,
                                              CharacterSkill.Crossbows)
    {

    }

}