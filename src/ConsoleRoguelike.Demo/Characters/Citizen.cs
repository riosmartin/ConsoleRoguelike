using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters;

public class Citizen : BaseHumanoid
{

    private List<Point> _currentPath = new List<Point>();

    public Citizen(string name) : base(name, 10, 1)
    {

    }

    public override CharacterAction GetAction(World world)
    {   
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

        _currentPath.RemoveAt(0);

        return action;
    }

    public override Attack GetMeleeAttack()
    {
        return new Attack(2, DamageType.Physical);
    }

    public override Attack GetRangedAttack()
    {
        return new Attack(1, DamageType.Physical);
    }
}