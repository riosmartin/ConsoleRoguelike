using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.GameRules.Events;

public record CharacterBuffChangedEvent : Event
{
    public Character Character { get; }
    public string BuffType { get; }
    public bool Active { get; }

    public CharacterBuffChangedEvent(Character character, string buffType, bool active)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        BuffType = buffType ?? throw new ArgumentNullException(nameof(buffType));
        Active = active;
    }
}