using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.GameRules.Events;

public record CharacterStatChangedEvent : Event
{
    public Character Character { get; }
    public CharacterStat Stat { get; }
    public int Delta { get; }

    public CharacterStatChangedEvent(Character character, CharacterStat stat, int delta)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Stat = stat;
        Delta = delta;
    }
}