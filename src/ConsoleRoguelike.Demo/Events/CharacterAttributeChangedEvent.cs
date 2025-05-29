using ConsoleRoguelike.Demo.Inhabitants.Signposts;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Demo.Events;

public record CharacterReadSignpostEvent : Event
{
    public Character Character { get; }
    public Signpost Signpost { get; }

    public CharacterReadSignpostEvent(Character character, Signpost signpost)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Signpost = signpost ?? throw new ArgumentNullException(nameof(signpost));
    }
}