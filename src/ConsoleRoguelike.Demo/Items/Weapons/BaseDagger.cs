using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Weapons;

public abstract class BaseDagger : BaseMeleeWeapon
{
    public BaseDagger(Guid id, 
                      ItemCondition condition, 
                      ItemQuality quality,
                      Material material,
                      float weight,
                      int baseValue,
                      BodyPart[] bodyParts,
                      int baseSpCost,
                      int meleeDamage) : base(id, 
                                              ItemCategory.WeaponDagger, 
                                              condition, 
                                              quality, 
                                              material,
                                              weight, 
                                              baseValue, 
                                              bodyParts, 
                                              baseSpCost, 
                                              meleeDamage,
                                              null,
                                              CharacterSkill.Daggers)
    {

    }

}