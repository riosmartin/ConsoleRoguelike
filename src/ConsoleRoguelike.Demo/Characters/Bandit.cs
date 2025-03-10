using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Maps.MapObjects;
using ConsoleRoguelike.Shared;
using ConsoleRoguelike.GameRules.Combat;

namespace ConsoleRoguelike.GameRules.Characters;

public class Bandit : Npc
{
    private static readonly int AggroDistance = 7;
    private List<Point> _currentPath = new List<Point>();
    private MapObject<TileInhabitant> _currentTarget;
    public Bandit(string name) : base(name, new ResourceI(10, 10), new ResourceI(0, 0), new ResourceI(2, 2, true), new ResourceI(1000, 1000))
    {

    }

    public override CharacterAction GetAction(GameState gameState)
    {
        Point performerPosition = gameState.CurrentMap.GetInhabitantPosition(this);
        if (_currentTarget is null)
            LookUpNewTarget(gameState, performerPosition);

        if (_currentTarget is null)
            return new PassAction();

        if (!gameState.CurrentMap.InhabitantExists(_currentTarget.Object)){
            
            LookUpNewTarget(gameState, performerPosition);
            if (_currentTarget is null)
                return new PassAction();
        }

        if (_currentTarget.Position.Distance(performerPosition) == 1)
            return new MeleeAttackAction(_currentTarget.Position);

        UpdatePath(gameState, performerPosition);

        if (_currentPath is null || !_currentPath.Any())
            return new PassAction();

        return new WalkAction(_currentPath.First() - gameState.CurrentMap.GetInhabitantPosition(this));
    }

    private void LookUpNewTarget(GameState gameState, Point performerPosition)
    {
        _currentTarget = null;
        _currentPath = null;
        MapObject<TileInhabitant> hero = gameState.CurrentMap.Inhabitants.Values.SingleOrDefault(x => x.Object is Hero);

        if (hero is not null && hero.Position.Distance(performerPosition) < AggroDistance)
            _currentTarget = hero;

        if (_currentTarget is null)
        {
            IEnumerable<MapObject<TileInhabitant>> citizens = gameState.CurrentMap.Inhabitants.Values.Where(x => x.Object is Citizen);
            citizens = citizens.OrderBy(x => x.Position.Distance(performerPosition));
            if (citizens.Any() && citizens.First().Position.Distance(performerPosition) < AggroDistance)
                _currentTarget = citizens.First();
        }
    }

    private void UpdatePath(GameState gameState, Point performerPosition)
    {
        _currentPath = gameState.CurrentMap.FindPath(performerPosition, _currentTarget.Position);
    }

    public override Attack GetMeleeAttack()
    {
        return new Attack(2);
    }

    public override Attack GetRangedAttack()
    {
        return null;
    }
}