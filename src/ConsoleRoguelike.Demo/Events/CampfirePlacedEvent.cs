using ConsoleRoguelike.Demo.Inhabitants.Campfires;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Demo.Events;

public record CampfirePlacedEvent : Event
{
    public Character Character { get; }
    public Campfire Campfire { get; }
    public Point Position { get; }

    public CampfirePlacedEvent(Character character, Campfire campfire, Point position)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Campfire = campfire ?? throw new ArgumentNullException(nameof(campfire));
        Position = position;
    }
}
