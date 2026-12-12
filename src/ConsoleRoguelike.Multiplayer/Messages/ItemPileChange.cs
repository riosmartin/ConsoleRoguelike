namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// A pile of items that appeared or changed, with every item it has now.
/// </summary>
public record ItemPileChange(Point Position, List<int> Items);
