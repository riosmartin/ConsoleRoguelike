using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.Demo.Items.Instances.Ammunition;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Weapons;

public abstract class BaseCrossbow : BaseRangedWeapon, ReloadableWeapon
{
    public bool IsLoaded { get; private set; } = true;
    public void Reload() => IsLoaded = true;
    public void Unload() => IsLoaded = false;

    public override void CaptureState(StateWriter writer)
    {
        base.CaptureState(writer);
        writer.Write("isLoaded", IsLoaded);
    }

    public override void RestoreState(StateReader reader)
    {
        base.RestoreState(reader);
        IsLoaded = !reader.Has("isLoaded") || reader.Read<bool>("isLoaded");
    }

    public override bool IsTwoHanded => true;
    public override Type AmmoType => typeof(Bolt);

    public BaseCrossbow(Guid id, 
                        ItemCondition condition, 
                        ItemQuality quality,
                        Material material,
                        float weight,
                        int baseValue,
                        int baseRangedDamage,
                        int baseRange) : base(id, 
                                              ItemCategory.WeaponCrossbow, 
                                              condition, 
                                              quality, 
                                              material,
                                              weight, 
                                              baseValue, 
                                              new BodyPart[] { BodyPart.MainHand}, 
                                              baseRangedDamage,
                                              baseRange,
                                              null,
                                              CharacterSkill.Crossbows)
    {

    }

}
