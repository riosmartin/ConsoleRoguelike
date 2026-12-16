namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// What changed in an entity: its captured values that are different, by path (<c>"resources.Hp"</c> is the Hp entry of the resources).
/// </summary>
public record EntityChange(int Entity, Dictionary<string, object> Values);
