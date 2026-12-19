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

        TileInhabitant target = world.CurrentMap.GetInhabitantAt(Target);
        if (target is null || target == performer || !target.CanBeAttacked() || !world.IsIntendedTarget(performer, Target, IntendedTarget))
            return new InvalidTargetResult();

        if (world.CurrentMap.GetInhabitantPosition(performer).Distance(Target) > weapon.GetRange(shooter))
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
        TileInhabitant target = world.CurrentMap.GetInhabitantAt(Target);
        int distance = (int)Math.Ceiling(world.CurrentMap.GetInhabitantPosition(performer).Distance(Target));
        Attack attack = performer.GetRangedAttacks(target, distance).Single();
        StealthCombat.PrepareAttack(attack, target, world, eventBag);
        shooter.RemoveItem(FindAmmo(shooter, weapon));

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
