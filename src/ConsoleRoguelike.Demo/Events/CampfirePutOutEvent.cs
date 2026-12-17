using ConsoleRoguelike.Demo.Inhabitants.Campfires;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Demo.Events;

public record CampfirePutOutEvent : Event
{
    public Campfire Campfire { get; }
    public Character Character { get; }

    public CampfirePutOutEvent(Campfire campfire, Character character)
    {
        Campfire = campfire ?? throw new ArgumentNullException(nameof(campfire));
        Character = character ?? throw new ArgumentNullException(nameof(character));
    }
}
