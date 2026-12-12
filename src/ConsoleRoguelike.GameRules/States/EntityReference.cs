namespace ConsoleRoguelike.GameRules.States;

/// <summary>
/// A captured reference to an entity (a character, an item, an inhabitant...), by its id.
/// </summary>
public record EntityReference(Guid Id);
