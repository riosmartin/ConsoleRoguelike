namespace ConsoleRoguelike.Application.Localization;

/// <summary>
/// SadConsole draws each character using its code as the glyph index, but the font follows code page 437 instead of Unicode.
/// This converts the letters and signs beyond ASCII to the characters that draw them. It must only be used on written texts:
/// the game's own symbols are glyph indexes already.
/// </summary>
public static class GlyphEncoder
{
    private const char UnknownCharacter = '?';

    //The glyphs from 128 to 168, in order.
    private const string FirstAccentedGlyphs = "ÇüéâäàåçêëèïîìÄÅÉæÆôöòûùÿÖÜ¢£¥₧ƒáíóúñÑªº¿";
    private const int FirstAccentedGlyphIndex = 128;

    private static readonly Dictionary<char, char> _glyphs = CreateGlyphs();

    private static Dictionary<char, char> CreateGlyphs()
    {
        Dictionary<char, char> glyphs = new Dictionary<char, char>
        {
            { '¡', (char)173 },
            { '«', (char)174 },
            { '»', (char)175 },
            { 'ß', (char)225 },
            { '°', (char)248 },
            //Code page 437 doesn't have these, so they were added to the font.
            { 'Á', (char)298 },
            { 'Í', (char)299 },
            { 'Ó', (char)300 },
            { 'Ú', (char)301 }
        };

        for (int i = 0; i < FirstAccentedGlyphs.Length; i++)
        {
            glyphs.Add(FirstAccentedGlyphs[i], (char)(FirstAccentedGlyphIndex + i));
        }

        return glyphs;
    }

    public static bool CanEncode(char character)
    {
        return IsAscii(character) || _glyphs.ContainsKey(character);
    }

    public static string Encode(string text)
    {
        return string.Concat(text.Select(Encode));
    }

    private static char Encode(char character)
    {
        if (IsAscii(character))
            return character;

        return _glyphs.TryGetValue(character, out char glyph) ? glyph : UnknownCharacter;
    }

    private static bool IsAscii(char character)
    {
        return character < 127;
    }
}
