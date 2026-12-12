using ConsoleRoguelike.GameRules.Characters.Factions;

namespace ConsoleRoguelike.GameRules.Events;

public record FactionBecameHostileEvent : Event
{
    public CharacterFaction Faction { get; }
    public CharacterFaction TargetFaction { get; }

    public FactionBecameHostileEvent(CharacterFaction faction, CharacterFaction targetFaction)
    {
        Faction = faction;
        TargetFaction = targetFaction;
    }
}
