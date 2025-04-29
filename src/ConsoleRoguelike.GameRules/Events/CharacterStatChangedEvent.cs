using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.GameRules.Events;

public record CharacterStatChangedEvent : Event
{
    public Character Character { get; }
    public CharacterStat Stat { get; }
    public float Delta { get; }

    public CharacterStatChangedEvent(Character character, CharacterStat stat, float delta)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Stat = stat;
        Delta = delta;
    }
}