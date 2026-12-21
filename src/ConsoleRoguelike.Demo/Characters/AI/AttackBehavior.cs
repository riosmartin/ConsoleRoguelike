using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Characters.AI;

/// <summary>
/// Follows a target and attacks it. It keeps the same target until it dies, it is lost, or someone else attacks the performer.
/// </summary>
public class AttackBehavior : AIBehavior
{
    private const int PathMargin = 8;
    private const int MaxBlockedActions = 3;

    private readonly CharacterDetector _targetDetector;
    private readonly bool _canMove;
    private readonly bool _avoidsTransitions;
    private Character _target;
    private Point _lastKnownPosition;
    private int _blockedActions;

    /// <param name="avoidsTransitions">It never steps on a transition, so it can't close it by fighting on it.</param>
    public AttackBehavior(CharacterDetector targetDetector, bool canMove = true, bool avoidsTransitions = false)
    {
        _avoidsTransitions = avoidsTransitions;
        _targetDetector = targetDetector ?? throw new ArgumentNullException(nameof(targetDetector));
        _canMove = canMove;
    }

    public CharacterAction GetAction(Character performer, World world)
    {
        SwitchToLastAttacker(performer, world);

        CharacterAction action = FollowTarget(performer, world);
        if (action is not null)
        {
            performer.PursuitTargetId = _target?.Id;
            return action;
        }
        performer.PursuitTargetId = null;

        Character newTarget = _targetDetector.Detect(performer, world).FirstOrDefault(x => CanReach(performer, x, world));
        if (newTarget is null)
            return null;

        SetTarget(newTarget, world);
        performer.PursuitTargetId = newTarget.Id;
        return FollowTarget(performer, world);
    }

    public void OnPlayerLeftMap()
    {
        if (_target is PlayerCharacter)
            ForgetTarget();
    }

    private void SwitchToLastAttacker(Character performer, World world)
    {
        Character lastAttacker = performer.LastAttacker;
        performer.ForgetLastAttacker();

        if (lastAttacker is not null && lastAttacker != _target && world.CurrentMap.InhabitantExists(lastAttacker))
            SetTarget(lastAttacker, world);
    }

    private void SetTarget(Character target, World world)
    {
        _target = target;
        _lastKnownPosition = world.CurrentMap.GetInhabitantPosition(target);
        _blockedActions = 0;
    }

    private void ForgetTarget()
    {
        _target = null;
        _blockedActions = 0;
    }

    /// <returns>Null if there isn't a target or it was given up.</returns>
    private CharacterAction FollowTarget(Character performer, World world)
    {
        if (_target is null)
            return null;

        if (!world.CurrentMap.InhabitantExists(_target) || !_targetDetector.IsRelevant(performer, _target, world))
        {
            ForgetTarget();
            return null;
        }

        Point performerPosition = world.CurrentMap.GetInhabitantPosition(performer);
        Point targetPosition = world.CurrentMap.GetInhabitantPosition(_target);

        bool aware = world.IsAwareOf(performer, _target);
        CharacterAction rangedAttack = aware ? GetRangedAttack(performer, targetPosition, world) : null;
        if (rangedAttack is not null)
        {
            _blockedActions = 0;
            _lastKnownPosition = targetPosition;
            return rangedAttack;
        }

        if (aware && performerPosition.IsAdjacent(targetPosition))
        {
            _blockedActions = 0;
            return new MeleeAttackAction(targetPosition);
        }

        bool isTargetVisible = aware && world.CanSee(performer, targetPosition);
        if (isTargetVisible)
            _lastKnownPosition = targetPosition;

        if (!_canMove || (!isTargetVisible && performerPosition == _lastKnownPosition))
        {
            ForgetTarget();
            return null;
        }

        return WalkToLastKnownPosition(performerPosition, world);
    }

    private CharacterAction WalkToLastKnownPosition(Point performerPosition, World world)
    {
        List<Point> path = world.CurrentMap.FindPath(performerPosition, _lastKnownPosition, PathMargin, _avoidsTransitions);

        //The path can always end in an occupied tile, e.g. if someone else is now where the target was last seen.
        if (path.Any() && !world.CurrentMap.IsOccupied(path.First()))
        {
            _blockedActions = 0;
            return new WalkAction(path.First() - performerPosition);
        }

        _blockedActions++;
        if (_blockedActions < MaxBlockedActions)
            return new PassAction();

        ForgetTarget();
        return null;
    }

    private bool CanReach(Character performer, Character target, World world)
    {
        Point performerPosition = world.CurrentMap.GetInhabitantPosition(performer);
        Point targetPosition = world.CurrentMap.GetInhabitantPosition(target);

        return performerPosition.IsAdjacent(targetPosition) || GetRangedAttack(performer, targetPosition, world) is not null
            || (_canMove && world.CurrentMap.FindPath(performerPosition, targetPosition, PathMargin, _avoidsTransitions).Any());
    }

    private static CharacterAction GetRangedAttack(Character performer, Point target, World world)
    {
        if (performer is not Humanoid humanoid || humanoid.GetEquipment(BodyPart.MainHand) is not RangedWeapon)
            return null;

        if (humanoid.GetEquipment(BodyPart.MainHand) is ReloadableWeapon { IsLoaded: false })
        {
            ReloadAction reload = new();
            return reload.Validate(performer, world) is SuccessfulActionResult ? reload : null;
        }
        RangedAttackAction action = new RangedAttackAction(target);
        if (action.Validate(performer, world) is not SuccessfulActionResult)
            return null;

        Point origin = world.CurrentMap.GetInhabitantPosition(performer);
        ProjectilePath path = ProjectilePath.Trace(world, origin, target);
        return path.Blocker == target && path.ImpactTarget == world.CurrentMap.GetInhabitantAt(target) ? action : null;
    }
}
