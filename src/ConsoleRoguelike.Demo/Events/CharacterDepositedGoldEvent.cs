using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Demo.Events;

public record CharacterDepositedGoldEvent : Event
{
    public Character Character { get; }
    public int Amount { get; }

    public CharacterDepositedGoldEvent(Character character, int amount)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Amount = amount;
    }
}
