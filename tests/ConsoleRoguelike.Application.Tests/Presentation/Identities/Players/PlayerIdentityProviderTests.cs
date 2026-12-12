using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Presentation.Identities.Maps;
using ConsoleRoguelike.Application.Presentation.Identities.Players;
using ConsoleRoguelike.Demo.Characters;

namespace ConsoleRoguelike.Application.Tests.Presentation.Identities.Players;

public class PlayerIdentityProviderTests
{
    private readonly PlayerIdentityProvider _provider = GameIdentities.Instance.PlayerIdentityProvider;

    [Fact]
    public void Colors_EverySlotHasItsOwn_AndTheFirstIsTheHerosWhite()
    {
        List<Color> colors = Enumerable.Range(0, PlayerIdentityProvider.Slots).Select(_provider.GetColor).ToList();

        Assert.Equal(PlayerIdentityProvider.Slots, colors.Distinct().Count());
        Assert.Equal(new Color(255, 255, 255), colors[0]);
        Assert.Equal(colors[0], _provider.GetColor(PlayerIdentityProvider.Slots));
    }

    [Fact]
    public void AwayMarker_IsTheYellowZ()
    {
        CellDecorator marker = _provider.GetAwayMarker();

        Assert.Equal(297, marker.Glyph);
        Assert.Equal(new Color(255, 255, 85), marker.Color);
    }

    [Fact]
    public void Glyph_IsTheCharactersInTheSlotColour_DimmedOutOfSight()
    {
        TileInhabitantIdentity heroIdentity = GameIdentities.Instance.TileInhabitantIdentityProvider.Get(new Hero(Guid.NewGuid(), "Bo", 100, 100));

        ColoredGlyph inSight = _provider.GetGlyph(heroIdentity, 1, true);
        ColoredGlyph explored = _provider.GetGlyph(heroIdentity, 1, false);

        Assert.Equal(heroIdentity.Symbol, (char)inSight.Glyph);
        Assert.Equal(_provider.GetColor(1), inSight.Foreground);
        Assert.Equal(heroIdentity.Symbol, (char)explored.Glyph);
        Assert.NotEqual(_provider.GetColor(1), explored.Foreground);
    }

    [Fact]
    public void GetSlot_IsThePlaceInTheWorldsPlayers()
    {
        Hero bo = new Hero(Guid.NewGuid(), "Bo", 100, 100);
        TestWorldBuilder builder = new TestWorldBuilder().WithPlayer(bo, new Point(6, 5));
        World world = builder.Build();

        Assert.Equal(0, PlayerIdentityProvider.GetSlot(world, builder.Hero));
        Assert.Equal(1, PlayerIdentityProvider.GetSlot(world, bo));
        Assert.Equal(-1, PlayerIdentityProvider.GetSlot(world, new Hero(Guid.NewGuid(), "Cy", 100, 100)));
    }

    [Fact]
    public void Constructor_WithFewerColoursThanSlots_Throws()
    {
        PlayerIdentity identity = new PlayerIdentity(new List<Color> { Color.White }, (char)297, Color.Yellow);

        Assert.Throws<ArgumentException>(() => new PlayerIdentityProvider(identity));
        Assert.Throws<ArgumentNullException>(() => new PlayerIdentityProvider(null));
    }
}
