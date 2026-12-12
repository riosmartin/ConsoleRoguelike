using ConsoleRoguelike.GameRules.Characters.Factions;

namespace ConsoleRoguelike.GameRules.States;

public record FactionHostilityState(CharacterFaction Faction, CharacterFaction TargetFaction);
