using ConsoleRoguelike.Demo.Characters.AI;
using ConsoleRoguelike.Demo.Worlds;

namespace ConsoleRoguelike.Demo.Characters;

/// <summary>
/// A guard that walks long routes between the gates, the plaza, the park and the streets of Lindernix.
/// </summary>
public class PatrolGuard : Guard
{
    private const int MinPause = 3;
    private const int MaxPause = 8;

    public PatrolGuard(Guid id, string name) : base(id, name, CreatePatrolBehavior())
    {

    }

    private static StrollBehavior CreatePatrolBehavior()
    {
        return new StrollBehavior(new Random(), _ => Lindernix.PatrolPlaces, Lindernix.Passages, MinPause, MaxPause);
    }
}
