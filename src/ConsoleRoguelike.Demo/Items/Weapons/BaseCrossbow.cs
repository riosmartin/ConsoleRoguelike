using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Weapons;

public abstract class BaseCrossbow : BaseRangedWeapon
{
    public override bool IsTwoHanded => true;

    public BaseCrossbow(Guid id, 
                        ItemCondition condition, 
                        ItemQuality quality,
                        Material material,
                        float weight,
                        int baseValue,
                        int baseSpCost,
                        int baseRangedDamage,
                        int baseRange) : base(id, 
                                              ItemCategory.WeaponCrossbow, 
                                              condition, 
                                              quality, 
                                              material,
                                              weight, 
                                              baseValue, 
                                              new BodyPart[] { BodyPart.MainHand}, 
                                              baseSpCost,
                                              baseRangedDamage,
                                              baseRange,
                                              null,
                                              CharacterSkill.Crossbows)
    {

    }

}