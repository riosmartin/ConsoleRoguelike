using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.Demo.Items.Instances.Ammunition;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Weapons;

public abstract class BaseBow : BaseRangedWeapon
{
    public override bool IsTwoHanded => true;
    public override Type AmmoType => typeof(Arrow);

    public BaseBow(Guid id, 
                   ItemCondition condition, 
                   ItemQuality quality, 
                   Material material,
                   float weight,
                   int baseValue,
                   int baseRangedDamage,
                   int baseRange) : base(id, 
                                           ItemCategory.WeaponBow, 
                                           condition, 
                                           quality,
                                           material,
                                           weight, 
                                           baseValue, 
                                           new BodyPart[] { BodyPart.MainHand}, 
                                           baseRangedDamage,
                                           baseRange,
                                           null,
                                           CharacterSkill.Bows)
    {

    }

}
