using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.GameRules.Events;

/// <summary>The resolved flight path of an arrow or bolt, before its impact is presented.</summary>
public record RangedProjectileEvent : Event
{
    public Character Attacker { get; }
    public List<Point> Path { get; }
    public bool ReachesTarget { get; }
    public bool HitsObstacle { get; }

    public RangedProjectileEvent(Character attacker, List<Point> path, bool reachesTarget, bool hitsObstacle)
    {
        Attacker = attacker ?? throw new ArgumentNullException(nameof(attacker));
        Path = path ?? throw new ArgumentNullException(nameof(path));
        ReachesTarget = reachesTarget;
        HitsObstacle = hitsObstacle;
    }
}
