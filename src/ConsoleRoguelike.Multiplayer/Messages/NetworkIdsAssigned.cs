namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// The entities the next update creates get the next network ids, in this order. It comes before the update, so the update can already refer to them.
/// </summary>
public record NetworkIdsAssigned(List<Guid> Ids);
