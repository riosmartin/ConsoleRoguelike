using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Weapons;

public abstract class BaseStaff : BaseMeleeWeapon
{
    public override bool IsTwoHanded => true;

    public BaseStaff(Guid id, 
                     ItemCondition condition, 
                     ItemQuality quality,
                     Material material,
                     float weight,
                     int baseValue,
                     int baseSpCost,
                     int meleeDamage) : base(id, 
                                             ItemCategory.WeaponBlunt, 
                                             condition, 
                                             quality, 
                                             material,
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