using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.Shared;
using ConsoleRoguelike.GameRules.Combat;

namespace ConsoleRoguelike.GameRules.Characters;

public class Citizen : Npc
{

    private List<Point> _currentPath = new List<Point>();

    public Citizen(string name) : base(name, new ResourceI(10, 10), new ResourceI(0, 0), new ResourceI(1, 1, true), new ResourceI(1000, 1000))
    {

    }

    public override CharacterAction GetAction(GameState gameState)
    {
        if (!_currentPath.Any())
            _currentPath = gameState.CurrentMap.FindPath(gameState.CurrentMap.GetInhabitantPosition(this), gameState.CurrentMap.GetRandomTilePosition(x => x is Tile.StoneFloor));
        
        if (!_currentPath.Any())
            return new PassAction();

        CharacterAction action = new WalkAction(_currentPath.First() - gameState.CurrentMap.GetInhabitantPosition(this));

        if (action.Validate(this, gameState) is not SuccessfulActionResult)
        {
            _currentPath.Clear();
            return new PassAction();
        }

        _currentPath.RemoveAt(0);

        return action;
    }

    public override Attack GetMeleeAttack()
    {
        return new Attack(2);
    }

    public override Attack GetRangedAttack()
    {
        return new Attack(1);
    }
}