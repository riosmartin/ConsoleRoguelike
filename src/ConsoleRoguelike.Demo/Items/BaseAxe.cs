using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items;

public abstract class BaseAxe : BaseMeleeWeapon
{
    public BaseAxe(Guid id, 
                   ItemCondition condition, 
                   ItemQuality quality, 
                   float weight,
                   int baseValue,
                   BodyPart[] bodyParts,
                   int baseSpCost,
                   int meleeDamage) : base(id, 
                                           ItemCategory.WeaponAxe, 
                                           condition, 
                                           quality, 
                                           weight, 
                                           baseValue, 
                                           bodyParts, 
                                           baseSpCost, 
                                           meleeDamage,
                                           null,
                                           CharacterSkill.Axes)
    {

    }

}