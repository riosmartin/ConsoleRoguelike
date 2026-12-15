using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters.AI;

/// <summary>
/// Stands at its post, and walks back to it when it isn't there, without stepping on transitions.
/// </summary>
public class ReturnToPostBehavior : AIBehavior
{
    private readonly Func<Character, Point> _getPost;

    /// <param name="getPost">The post of that character, or Point.None if it has none.</param>
    public ReturnToPostBehavior(Func<Character, Point> getPost)
    {
        _getPost = getPost ?? throw new ArgumentNullException(nameof(getPost));
    }

    public CharacterAction GetAction(Character performer, World world)
    {
        Point post = _getPost(performer);
        if (post == Point.None)
            return null;

        Point position = world.CurrentMap.GetInhabitantPosition(performer);
        if (position == post)
            return new PassAction();

        //From the post, so it also gets close while someone else stands on it.
        WalkingDistances distances = new WalkingDistances(world.CurrentMap, new[] { post }, int.MaxValue, performer, true);
        List<Point> steps = PointExtensions.OrthogonalDirections.Select(x => position + x)
                                                                .Where(x => !world.CurrentMap.IsOccupied(x) && distances.Get(x) < (distances.Get(position) ?? int.MaxValue))
                                                                .OrderBy(x => distances.Get(x))
                                                                .ToList();

        return steps.Any() ? new WalkAction(steps.First() - position) : new PassAction();
    }

    public void OnPlayerLeftMap()
    {

    }
}
