using ConsoleRoguelike.Demo.Characters.Conversations;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Conversations;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters;

public class Citizen : BaseHumanoid
{
    private List<Point> _currentPath = new List<Point>();

    public Citizen(Guid id, string name) : base(id, name, 100, 50, null)
    {

    }

    public override CharacterAction GetAction(World world)
    {
        /*
        if (!_currentPath.Any())
            _currentPath = world.CurrentMap.FindPath(world.CurrentMap.GetInhabitantPosition(this), world.CurrentMap.GetRandomTilePosition(x => x is Tile.StoneFloor));
        
        if (!_currentPath.Any())
            return new PassAction();

        CharacterAction action = new WalkAction(_currentPath.First() - world.CurrentMap.GetInhabitantPosition(this));

        if (action.Validate(this, world) is not SuccessfulActionResult)
        {
            _currentPath.Clear();
            return new PassAction();
        }

        _currentPath.RemoveAt(0);*/
        return new PassAction();
        //return action;
    }
}