using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Trades;

public static class TraderExtensions
{
    private const float MaxPriceBartering = 100f;

    /// <summary>
    /// The bartering that prices count. The stat has no limits, but beyond these buying to sell again would make a profit.
    /// </summary>
    public static float GetPriceBartering(this Trader trader)
    {
        return Math.Clamp(trader.Bartering, 0f, MaxPriceBartering);
    }

    /// <summary>
    /// Whether that customer can deal with it now: it is on the map, as it can die or be left behind, and it doesn't refuse the customer.
    /// </summary>
    public static bool Serves(this Trader trader, Character customer, World world)
    {
        return trader is TileInhabitant inhabitant && world.CurrentMap.InhabitantExists(inhabitant) && !trader.RefusesService(customer, world);
    }
}
