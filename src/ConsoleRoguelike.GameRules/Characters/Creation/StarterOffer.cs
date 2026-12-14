using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Characters.Creation;

/// <summary>One stock unit with a price fixed for the lifetime of the draft.</summary>
public record StarterOffer(int Id, Item Item, int Price);
