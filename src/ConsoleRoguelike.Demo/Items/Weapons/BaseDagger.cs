using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Gathering;

namespace ConsoleRoguelike.Demo.Items.Weapons;

public abstract class BaseDagger : BaseMeleeWeapon, GatheringTool
{
    public GatheringActivity GatheringActivity => GatheringActivity.Woodcutting;
    public int GatheringMaterialBonus => Material.GetGatheringBonus();
    public bool IsImprovisedGatheringTool => true;

    public BaseDagger(Guid id, 
                      ItemCondition condition, 
                      ItemQuality quality,
                      Material material,
                      float weight,
                      int baseValue,
                      BodyPart[] bodyParts,
                      int meleeDamage) : base(id, 
                                              ItemCategory.WeaponDagger, 
                                              condition, 
                                              quality, 
                                              material,
                                              weight, 
                                              baseValue, 
                                              bodyParts, 
                                              meleeDamage,
                                              null,
                                              CharacterSkill.Daggers)
    {

    }

}
