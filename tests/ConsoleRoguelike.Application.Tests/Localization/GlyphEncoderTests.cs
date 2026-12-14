using ConsoleRoguelike.Application.Localization;

namespace ConsoleRoguelike.Application.Tests.Localization;

public class GlyphEncoderTests
{
    [Theory]
    [InlineData('Ç', 128)]
    [InlineData('ü', 129)]
    [InlineData('é', 130)]
    [InlineData('É', 144)]
    [InlineData('Ü', 154)]
    [InlineData('á', 160)]
    [InlineData('í', 161)]
    [InlineData('ó', 162)]
    [InlineData('ú', 163)]
    [InlineData('ñ', 164)]
    [InlineData('Ñ', 165)]
    [InlineData('¿', 168)]
    [InlineData('¡', 173)]
    [InlineData('Á', 298)]
    [InlineData('Í', 299)]
    [InlineData('Ó', 300)]
    [InlineData('Ú', 301)]
    public void Encode_LettersAndSignsBeyondAscii_AreTheirGlyphs(char character, int glyph)
    {
        Assert.Equal(glyph, Assert.Single(GlyphEncoder.Encode(character.ToString())));
        Assert.True(GlyphEncoder.CanEncode(character));
    }

    [Fact]
    public void Encode_Ascii_IsKept()
    {
        string ascii = string.Concat(Enumerable.Range(32, 95).Select(x => (char)x)) + "\n";

        Assert.Equal(ascii, GlyphEncoder.Encode(ascii));
        Assert.All(ascii, x => Assert.True(GlyphEncoder.CanEncode(x)));
    }

    [Theory]
    [InlineData('…')]
    [InlineData('—')]
    [InlineData('ж')]
    public void Encode_CharactersTheFontLacks_AreQuestionMarks(char character)
    {
        Assert.Equal("?", GlyphEncoder.Encode(character.ToString()));
        Assert.False(GlyphEncoder.CanEncode(character));
    }
}
