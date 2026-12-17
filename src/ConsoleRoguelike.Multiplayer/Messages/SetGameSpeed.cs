namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// A player wants continuous time to pass at this speed. It says the speed instead of a step, so two players at once don't add up.
/// </summary>
public record SetGameSpeed(int Speed);
