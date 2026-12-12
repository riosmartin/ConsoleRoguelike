using ConsoleRoguelike.Application.Presentation.Identities.Maps;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Application.Presentation.Identities.Players;

/// <summary>
/// The look of each player: its character's glyph in the colour of its slot, and the away marker.
/// </summary>
public class PlayerIdentityProvider
{
    public const int Slots = 8;

    private readonly PlayerIdentity _identity;

    public PlayerIdentityProvider(PlayerIdentity identity)
    {
        _identity = identity ?? throw new ArgumentNullException(nameof(identity));
        if (identity.Colors.Count < Slots)
            throw new ArgumentException($"Tried initializing {identity.Colors.Count} player colours when there should be {Slots}");
    }

    /// <summary>
    /// The player's slot: its place in the world's players, which is the order they joined the lobby. -1 if it isn't one of them.
    /// </summary>
    public static int GetSlot(World world, PlayerCharacter player)
    {
        for (int i = 0; i < world.Players.Count; i++)
        {
            if (world.Players[i] == player)
                return i;
        }
        return -1;
    }

    public Color GetColor(int slot)
    {
        return _identity.Colors[slot % _identity.Colors.Count];
    }

    /// <summary>
    /// The player's glyph, in the colour of its slot. In an explored tile (not in sight now) it is dimmed like every other glyph.
    /// </summary>
    public ColoredGlyph GetGlyph(TileInhabitantIdentity characterIdentity, int slot, bool inSight)
    {
        Color color = GetColor(slot);
        return inSight ? new ColoredGlyph(color, Color.Transparent, characterIdentity.Symbol) : new ColoredGlyph(color.GetExploredColor(), Color.Black, characterIdentity.Symbol);
    }

    public CellDecorator GetAwayMarker()
    {
        return new CellDecorator(_identity.AwayMarkerColor, _identity.AwayMarkerSymbol, Mirror.None);
    }
}
