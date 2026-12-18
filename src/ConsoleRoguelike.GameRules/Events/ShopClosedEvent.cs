using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.GameRules.Events;

public record ShopClosedEvent : Event
{
    public PlayerCharacter Player { get; }

    public ShopClosedEvent(PlayerCharacter player) => Player = player ?? throw new ArgumentNullException(nameof(player));
}
