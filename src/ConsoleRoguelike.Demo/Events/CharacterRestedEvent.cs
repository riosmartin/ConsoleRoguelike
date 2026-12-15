using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Demo.Events;

public record CharacterRestedEvent : Event
{
    public Character Character { get; }
    public int Price { get; }

    public CharacterRestedEvent(Character character, int price)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Price = price;
    }
}
