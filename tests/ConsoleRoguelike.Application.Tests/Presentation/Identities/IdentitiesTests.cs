using ConsoleRoguelike.Application.Presentation.Identities.Characters.Factions;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Skills;
using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Application.Presentation.Identities.Maps;
using ConsoleRoguelike.Demo.Characters;

namespace ConsoleRoguelike.Application.Tests.Presentation.Identities;

public class IdentitiesTests
{
    [Fact]
    public void SkillIdentity_GetSymbolString_ColorsTheSymbolWithTheBrightColor()
    {
        SkillIdentity identity = new SkillIdentity("Swords", "description", new List<string>(), new List<string>(), new Color(1, 2, 3), new Color(4, 5, 6), 'S');

        Assert.Equal("[c:r f:1,2,3]S[c:u]", identity.GetSymbolString());
    }

    [Fact]
    public void SkillIdentity_NullArguments_ThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new SkillIdentity(null, "d", new List<string>(), new List<string>(), Color.White, Color.White, 's'));
        Assert.Throws<ArgumentNullException>(() => new SkillIdentity("n", null, new List<string>(), new List<string>(), Color.White, Color.White, 's'));
        Assert.Throws<ArgumentNullException>(() => new SkillIdentity("n", "d", null, new List<string>(), Color.White, Color.White, 's'));
        Assert.Throws<ArgumentNullException>(() => new SkillIdentity("n", "d", new List<string>(), null, Color.White, Color.White, 's'));
    }

    [Fact]
    public void CharacterResourceIdentity_GetColoredSymbolString_ColorsTheSymbol()
    {
        CharacterResourceIdentity identity = new CharacterResourceIdentity("Hp", '♥', new Color(200, 0, 0));

        Assert.Equal("[c:r f:200,0,0]♥[c:u]", identity.GetColoredSymbolString());
    }

    [Fact]
    public void ItemCategoryIdentity_GetSymbolString_ReturnsTheSymbol()
    {
        Assert.Equal("/", new ItemCategoryIdentity("Sword", '/').GetSymbolString());
    }

    [Fact]
    public void TileIdentity_GetGlyph_ReturnsANewGlyphWithTheTileColorAndSymbol()
    {
        TileIdentity identity = new TileIdentity("Water", Color.Blue, '~');

        ColoredGlyph glyph = identity.GetGlyph();

        Assert.Equal(Color.Blue, glyph.Foreground);
        Assert.Equal(Color.Transparent, glyph.Background);
        Assert.Equal('~', glyph.GlyphCharacter);
        Assert.NotSame(glyph, identity.GetGlyph());
    }

    [Fact]
    public void TileInhabitantIdentity_GetGlyph_ReturnsTheSameCachedGlyph()
    {
        TileInhabitantIdentity identity = new TileInhabitantIdentity("Bandit", Color.Red, 'B');

        ColoredGlyph glyph = identity.GetGlyph();

        Assert.Equal(Color.Red, glyph.Foreground);
        Assert.Equal('B', glyph.GlyphCharacter);
        Assert.Same(glyph, identity.GetGlyph());
    }

    [Fact]
    public void TileInhabitantIdentity_GetFullName_AddsTheNameOfCharactersThatHaveOne()
    {
        TileInhabitantIdentity identity = new TileInhabitantIdentity("Citizen", Color.Red, 'C');

        Assert.Equal("Citizen Bob", identity.GetFullName(new Citizen(Guid.NewGuid(), "Bob")));
        Assert.Equal("Citizen", identity.GetFullName(new Citizen(Guid.NewGuid(), string.Empty)));
        Assert.Equal("Citizen", identity.GetFullName(new ConsoleRoguelike.Demo.Inhabitants.Signposts.Signpost(Guid.NewGuid(), default)));
    }

    [Fact]
    public void TileInhabitantIdentity_GetFullName_OfAHeadstone_SaysWhoseItIs()
    {
        TileInhabitantIdentity identity = new TileInhabitantIdentity("Headstone", Color.Purple, 'H');

        Assert.Equal("Headstone of Ana", identity.GetFullName(new Headstone(Guid.NewGuid(), new Hero(Guid.NewGuid(), "Ana", 100, 100))));
    }

    [Fact]
    public void NameBasedIdentities_NullName_ThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new TileIdentity(null, Color.White, 't'));
        Assert.Throws<ArgumentNullException>(() => new CharacterResourceIdentity(null, 'r', Color.White));
        Assert.Throws<ArgumentNullException>(() => new ItemCategoryIdentity(null, 'c'));
        Assert.Throws<ArgumentNullException>(() => new FactionIdentity(null, Color.White));
    }

    [Fact]
    public void GetExploredGlyph_ReturnsTheGlyphAtHalfAlphaOverAnOpaqueBackground()
    {
        ColoredGlyph tileGlyph = new TileIdentity("Water", Color.Blue, '~').GetExploredGlyph();
        ColoredGlyph inhabitantGlyph = new TileInhabitantIdentity("Signpost", Color.Red, 's').GetExploredGlyph();

        Assert.Equal(Color.Blue.SetAlpha(128), tileGlyph.Foreground);
        Assert.Equal(Color.Black, tileGlyph.Background);
        Assert.Equal('~', tileGlyph.GlyphCharacter);
        Assert.Equal(Color.Red.SetAlpha(128), inhabitantGlyph.Foreground);
        Assert.Equal(Color.Black, inhabitantGlyph.Background);
        Assert.Equal('s', inhabitantGlyph.GlyphCharacter);
    }
}
