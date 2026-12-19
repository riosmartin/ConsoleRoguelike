using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;

namespace ConsoleRoguelike.GameRules.Events;

public record PassiveAbilityChangedEvent : Event
{
    public Character Character { get; }
    public PassiveAbility Ability { get; }
    public bool Active { get; }

    public PassiveAbilityChangedEvent(Character character, PassiveAbility ability, bool active)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Ability = ability ?? throw new ArgumentNullException(nameof(ability));
        Active = active;
    }
}