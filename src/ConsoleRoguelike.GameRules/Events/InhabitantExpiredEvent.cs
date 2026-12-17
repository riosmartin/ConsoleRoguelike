using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.GameRules.Events;

public record InhabitantExpiredEvent : Event
{
    public TileInhabitant Inhabitant { get; }

    public InhabitantExpiredEvent(TileInhabitant inhabitant)
    {
        Inhabitant = inhabitant ?? throw new ArgumentNullException(nameof(inhabitant));
    }
}
