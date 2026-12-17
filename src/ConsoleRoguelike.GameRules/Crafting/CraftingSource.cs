namespace ConsoleRoguelike.GameRules.Crafting;

/// <summary>
/// What a recipe can need besides its ingredients, without saying what gives it: tiles (<see cref="Maps.TileExtensions.Provides"/>)
/// and <see cref="CraftingSourceProvider"/>s do.
/// </summary>
public enum CraftingSource
{
    Fire,
    Water,
    Anvil,
}
