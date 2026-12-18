using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.GameRules.Events;

public record ShopClosingSoonEvent : Event
{
    public PlayerCharacter Player { get; }

    public ShopClosingSoonEvent(PlayerCharacter player) => Player = player ?? throw new ArgumentNullException(nameof(player));
}
