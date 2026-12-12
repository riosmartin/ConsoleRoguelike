namespace ConsoleRoguelike.GameRules.States;

/// <summary>
/// A captured value object (a mutator, an on-hit effect, a buff, an item condition...): its type and the arguments of the
/// constructor that creates it again, by parameter name.
/// </summary>
public record ValueState(string Type, Dictionary<string, object> Arguments);
