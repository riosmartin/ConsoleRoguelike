using ConsoleRoguelike.Application.Presentation.Identities.Characters.Factions;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Skills;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Stats;
using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Application.Presentation.Identities.Maps;
using ConsoleRoguelike.Demo.Characters;

namespace ConsoleRoguelike.Application.Tests.Presentation.Identities;

public class IdentitiesTests
{
    [Fact]
    public void SkillIdentity_GetSymbolString_ColorsTheSymbolWithTheBrightColor()
    {
        SkillIdentity identity = new SkillIdentity("skill-Swords", "skill-Swords.description", "skill-Swords.leveling-benefits", "skill-Swords.trained-by", new Color(1, 2, 3), new Color(4, 5, 6), 'S');

        Assert.Equal("[c:r f:1,2,3]S[c:u]", identity.GetSymbolString());
    }

    [Fact]
    public void SkillIdentity_BenefitsAndTraining_AreTheLinesOfTheirTexts()
    {
        SkillIdentity identity = new SkillIdentity("skill-RedMagic", "skill-RedMagic.description", "skill-RedMagic.leveling-benefits", "skill-RedMagic.trained-by", Color.White, Color.White, 's');

        Assert.Equal("Red Magic", identity.Name);
        Assert.Equal(new[] { "+1 Red Mana", "+Red spell power" }, identity.LevelingBenefits);
        Assert.Equal(new[] { "Casting Red spells", "Creating Red spell scrolls", "Crafting Red magic items", "Using Red spells as crafting sources" }, identity.TrainedBy);
    }

    [Fact]
    public void StatIdentity_WithoutADescriptionKey_HasAnEmptyDescription()
    {
        Assert.Equal(string.Empty, new StatIdentity("stat-Dodge").Description);
        Assert.Equal("Dodge Chance", new StatIdentity("stat-Stealth", "stat-Dodge").Description);
    }

    [Fact]
    public void SkillIdentity_NullArguments_ThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new SkillIdentity(null, "d", "l", "t", Color.White, Color.White, 's'));
        Assert.Throws<ArgumentNullException>(() => new SkillIdentity("n", null, "l", "t", Color.White, Color.White, 's'));
        Assert.Throws<ArgumentNullException>(() => new SkillIdentity("n", "d", null, "t", Color.White, Color.White, 's'));
        Assert.Throws<ArgumentNullException>(() => new SkillIdentity("n", "d", "l", null, Color.White, Color.White, 's'));
    }

    [Fact]
    public void CharacterResourceIdentity_GetColoredSymbolString_ColorsTheSymbol()
    {
        CharacterResourceIdentity identity = new CharacterResourceIdentity("resource-Hp", '♥', new Color(200, 0, 0));

        Assert.Equal("[c:r f:200,0,0]♥[c:u]", identity.GetColoredSymbolString());
    }

    [Fact]
    public void ItemCategoryIdentity_GetSymbolString_ReturnsTheSymbol()
    {
        Assert.Equal("/", new ItemCategoryIdentity("item-category-WeaponSword", '/').GetSymbolString());
    }

    [Fact]
    public void TileIdentity_GetGlyph_ReturnsANewGlyphWithTheTileColorAndSymbol()
    {
        TileIdentity identity = new TileIdentity("tile-Water", Color.Blue, '~');

        ColoredGlyph glyph = identity.GetGlyph();

        Assert.Equal(Color.Blue, glyph.Foreground);
        Assert.Equal(Color.Transparent, glyph.Background);
        Assert.Equal('~', glyph.GlyphCharacter);
        Assert.NotSame(glyph, identity.GetGlyph());
    }

    [Fact]
    public void TileInhabitantIdentity_GetGlyph_ReturnsTheSameCachedGlyph()
    {
        TileInhabitantIdentity identity = new TileInhabitantIdentity("inhabitant-Bandit", Color.Red, 'B');

        ColoredGlyph glyph = identity.GetGlyph();

        Assert.Equal(Color.Red, glyph.Foreground);
        Assert.Equal('B', glyph.GlyphCharacter);
        Assert.Same(glyph, identity.GetGlyph());
    }

    [Fact]
    public void TileInhabitantIdentity_GetFullName_AddsTheNameOfCharactersThatHaveOne()
    {
        TileInhabitantIdentity identity = new TileInhabitantIdentity("inhabitant-Citizen", Color.Red, 'C');

        Assert.Equal("Citizen Bob", identity.GetFullName(new Citizen(Guid.NewGuid(), "Bob")));
        Assert.Equal("Citizen", identity.GetFullName(new Citizen(Guid.NewGuid(), string.Empty)));
        Assert.Equal("Citizen", identity.GetFullName(new ConsoleRoguelike.Demo.Inhabitants.Signposts.Signpost(Guid.NewGuid(), default)));
    }

    [Fact]
    public void TileInhabitantIdentity_GetFullName_OfAHeadstone_SaysWhoseItIs()
    {
        TileInhabitantIdentity identity = new TileInhabitantIdentity("inhabitant-Headstone", Color.Purple, 'H');

        Assert.Equal("Headstone of Ana", identity.GetFullName(new Headstone(Guid.NewGuid(), new Hero(Guid.NewGuid(), "Ana", 100))));
    }

    [Fact]
    public void NameBasedIdentities_NullNameKey_ThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new TileIdentity(null, Color.White, 't'));
        Assert.Throws<ArgumentNullException>(() => new CharacterResourceIdentity(null, 'r', Color.White));
        Assert.Throws<ArgumentNullException>(() => new ItemCategoryIdentity(null, 'c'));
        Assert.Throws<ArgumentNullException>(() => new FactionIdentity(null, Color.White));
    }

    [Fact]
    public void GetExploredGlyph_ReturnsTheGlyphAtHalfAlphaOverAnOpaqueBackground()
    {
        ColoredGlyph tileGlyph = new TileIdentity("tile-Water", Color.Blue, '~').GetExploredGlyph();
        ColoredGlyph inhabitantGlyph = new TileInhabitantIdentity("inhabitant-Signpost", Color.Red, 's').GetExploredGlyph();

        Assert.Equal(Color.Blue.SetAlpha(128), tileGlyph.Foreground);
        Assert.Equal(Color.Black, tileGlyph.Background);
        Assert.Equal('~', tileGlyph.GlyphCharacter);
        Assert.Equal(Color.Red.SetAlpha(128), inhabitantGlyph.Foreground);
        Assert.Equal(Color.Black, inhabitantGlyph.Background);
        Assert.Equal('s', inhabitantGlyph.GlyphCharacter);
    }

    [Fact]
    public void TileIdentity_WithFrames_RepeatsThem_AndKeepsItsSymbolWhenExplored()
    {
        TileIdentity identity = new TileIdentity("tile-Water", Color.Blue, '~', new[] { '1', '2' });

        Assert.True(identity.IsAnimated);
        Assert.Equal(new int[] { '1', '2', '1' }, Enumerable.Range(0, 3).Select(x => identity.GetGlyph(x).Glyph));
        Assert.Equal('~', identity.GetExploredGlyph().Glyph);
    }

    [Fact]
    public void TileIdentity_WithoutFrames_AlwaysHasItsSymbol()
    {
        TileIdentity identity = new TileIdentity("tile-Water", Color.Blue, '~');

        Assert.False(identity.IsAnimated);
        Assert.Equal('~', identity.GetGlyph(5).Glyph);
    }
}
