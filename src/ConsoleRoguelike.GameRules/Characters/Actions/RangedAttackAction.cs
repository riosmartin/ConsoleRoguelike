using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Combat.OnHitEffects;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class RangedAttackAction : CharacterAction
{
    public Point Target { get; }
    public TileInhabitant IntendedTarget { get; }

    public RangedAttackAction(Point target, TileInhabitant intendedTarget = null)
    {
        Target = target;
        IntendedTarget = intendedTarget;
    }

    public ActionResult Validate(Character performer, World world)
    {
        Humanoid shooter = (Humanoid)performer;
        if (shooter.GetEquipment(BodyPart.MainHand) is not RangedWeapon weapon)
            return new NoRangedWeaponResult();

        if (weapon is ReloadableWeapon { IsLoaded: false })
            return new ReloadRequiredResult();

        Point origin = world.CurrentMap.GetInhabitantPosition(performer);
        if (Target == origin || world.CurrentMap.IsOutOfBounds(Target) ||
            IntendedTarget is not null && !world.IsIntendedTarget(performer, Target, IntendedTarget))
            return new InvalidTargetResult();

        if (origin.Distance(Target) > weapon.GetRange(shooter))
            return new OutOfRangeResult();

        if (!world.CanSee(performer, Target))
            return new OutOfLineOfSightResult();

        if (FindAmmo(shooter, weapon) is null)
            return new NotEnoughAmmoResult();

        return new SuccessfulActionResult();
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Humanoid shooter = (Humanoid)performer;
        RangedWeapon weapon = (RangedWeapon)shooter.GetEquipment(BodyPart.MainHand);
        Point origin = world.CurrentMap.GetInhabitantPosition(performer);
        ProjectilePath path = ProjectilePath.Trace(world, origin, Target);
        TileInhabitant target = path.ImpactTarget;
        shooter.RemoveItem(FindAmmo(shooter, weapon));
        if (weapon is ReloadableWeapon reloadable)
            reloadable.Unload();

        if (target?.CanBeAttacked() != true)
        {
            StealthCombat.BreakStealth(performer, world, eventBag);
            eventBag.AddEvent(new RangedProjectileEvent(performer, path.Cells, false, path.Blocker.HasValue));
            return;
        }

        int distance = (int)Math.Ceiling(origin.Distance(path.Blocker.Value));
        Attack attack = performer.GetRangedAttacks(target, distance).Single();
        StealthCombat.PrepareAttack(attack, target, world, eventBag);
        eventBag.AddEvent(new RangedProjectileEvent(performer, path.Cells, true, false));

        int eventIndex = eventBag.Events.Count;
        AttackResult result = target.ReceiveAttack(attack, world, eventBag);
        eventBag.InsertEvent(new RangedAttackEvent(performer, target, result), eventIndex);

        if (result.Type == AttackResultType.Hit)
        {
            foreach (OnHitEffect effect in attack.OnHitEffects)
                effect.Apply(performer, target, world, eventBag);
        }
        SkillExperience.AwardAttack(attack, target, result, eventBag);
    }

    private static Item FindAmmo(Humanoid shooter, RangedWeapon weapon)
    {
        return shooter.GetItems().FirstOrDefault(item => item.GetType() == weapon.AmmoType);
    }

    public bool ConsumesTurn => true;

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int>();
    }
}
