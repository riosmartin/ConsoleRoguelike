using ConsoleRoguelike.GameRules.Engine.Time;

namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// A player wants time to pass this way. It says the mode instead of toggling it, so two players at once don't cancel each other.
/// </summary>
public record SetTimeMode(TimeMode TimeMode);
