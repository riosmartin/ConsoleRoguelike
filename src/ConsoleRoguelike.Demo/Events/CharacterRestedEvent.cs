using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Demo.Events;

public record CharacterRestedEvent : Event
{
    public Character Character { get; }
    public int Price { get; }
    public int Hours { get; }
    public int WakeRound { get; }

    public CharacterRestedEvent(Character character, int price, int hours, int wakeRound)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Price = price;
        Hours = hours;
        WakeRound = wakeRound;
    }
}
