namespace ConsoleRoguelike.GameRules.States;

/// <summary>
/// The captured state of a <see cref="Restorable"/> entity: its type, its id and the values it wrote.
/// </summary>
public record EntityState(string Type, Guid Id, Dictionary<string, object> Values);
