using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Maps.MapObjects;
using ConsoleRoguelike.Shared;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters;

public class Bandit : BaseHumanoid
{
    private static readonly int AggroDistance = 7;
    private List<Point> _currentPath = new List<Point>();
    private MapObject<TileInhabitant> _currentTarget;
    public Bandit(string name) : base(name, 8, 2)
    {

    }

    public override CharacterAction GetAction(World world)
    {
        Point performerPosition = world.CurrentMap.GetInhabitantPosition(this);
        if (_currentTarget is null)
            LookUpNewTarget(world, performerPosition);

        if (_currentTarget is null)
            return new PassAction();

        if (!world.CurrentMap.InhabitantExists(_currentTarget.Object))
        {

            LookUpNewTarget(world, performerPosition);
            if (_currentTarget is null)
                return new PassAction();
        }

        if (_currentTarget.Position.Distance(performerPosition) == 1)
            return new MeleeAttackAction(_currentTarget.Position);

        UpdatePath(world, performerPosition);

        if (_currentPath is null || !_currentPath.Any())
            return new PassAction();

        return new WalkAction(_currentPath.First() - world.CurrentMap.GetInhabitantPosition(this));
    }

    private void LookUpNewTarget(World world, Point performerPosition)
    {
        _currentTarget = null;
        _currentPath = null;
        MapObject<TileInhabitant> hero = world.CurrentMap.Inhabitants.Values.SingleOrDefault(x => x.Object is Hero);

        if (hero is not null && hero.Position.Distance(performerPosition) < AggroDistance)
            _currentTarget = hero;

        if (_currentTarget is null)
        {
            IEnumerable<MapObject<TileInhabitant>> citizens = world.CurrentMap.Inhabitants.Values.Where(x => x.Object is Citizen);
            citizens = citizens.OrderBy(x => x.Position.Distance(performerPosition));
            if (citizens.Any() && citizens.First().Position.Distance(performerPosition) < AggroDistance)
                _currentTarget = citizens.First();
        }
    }

    private void UpdatePath(World world, Point performerPosition)
    {
        _currentPath = world.CurrentMap.FindPath(performerPosition, _currentTarget.Position, 3);
    }

    public override Attack GetMeleeAttack()
    {
        return new Attack(2, DamageType.Physical);
    }

    public override Attack GetRangedAttack()
    {
        return null;
    }
}