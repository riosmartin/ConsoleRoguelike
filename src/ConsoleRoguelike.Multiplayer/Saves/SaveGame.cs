using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.Multiplayer.Saves;

/// <summary>
/// A whole save file: its information and the world, as a full snapshot captures it.
/// </summary>
public record SaveGame(SaveGameInfo Info, WorldState World);
