using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Application.Screens.Crafting;

/// <summary>
/// What the player chose in the crafting screen. It lasts while the screens of the game do.
/// </summary>
public class CraftingOptions
{
    public CraftingPreference Preference { get; private set; } = CraftingPreference.Cheapest;
    public bool ShowsUnknown { get; private set; } = true;
    public bool ShowsOnlyCraftable { get; private set; }

    public void TogglePreference()
    {
        Preference = Preference is CraftingPreference.Cheapest ? CraftingPreference.MostValuable : CraftingPreference.Cheapest;
    }

    public void ToggleUnknown()
    {
        ShowsUnknown = !ShowsUnknown;
    }

    public void ToggleOnlyCraftable()
    {
        ShowsOnlyCraftable = !ShowsOnlyCraftable;
    }

    public bool Shows(RecipeEntry entry)
    {
        return (ShowsUnknown || entry.IsKnown) && (!ShowsOnlyCraftable || entry.CanCraft);
    }
}
