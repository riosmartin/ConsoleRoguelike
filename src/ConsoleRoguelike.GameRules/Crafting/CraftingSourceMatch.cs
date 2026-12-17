using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.GameRules.Crafting;

/// <summary>
/// What gives a source to a crafter: either a tile or a provider.
/// </summary>
public class CraftingSourceMatch
{
    public Tile? Tile { get; }
    public CraftingSourceProvider Provider { get; }

    public CraftingSourceMatch(Tile tile)
    {
        Tile = tile;
    }

    public CraftingSourceMatch(CraftingSourceProvider provider)
    {
        Provider = provider ?? throw new ArgumentNullException(nameof(provider));
    }
}
