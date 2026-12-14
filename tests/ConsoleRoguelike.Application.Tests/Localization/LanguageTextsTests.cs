using ConsoleRoguelike.Application.Localization;

namespace ConsoleRoguelike.Application.Tests.Localization;

public class LanguageTextsTests
{
    private static readonly string[] Genders = { "masculine", "feminine", "masculine-plural" };

    private const string Texts = @"
item-Sword = { $count ->
    [one] Espada
   *[other] Espadas
}
    .gender = feminine
    .description = ¡Una espada pesada!
item-Gilded = { $item } { $gender ->
    [feminine] dorada
    [masculine-plural] dorados
   *[masculine] dorado
}
only-attribute =
    .title = Título
leave = [Salir]
failed = [c:r f:AnsiRedBright]Fallaste[c:u] al robar { $item }
cost = Cuesta ${ $price }, más { SYMBOL(""Hp"") }
";

    private static LanguageTexts Create(params string[] files)
    {
        return new LanguageTexts("es", files, new Dictionary<string, Func<string, string>> { { "SYMBOL", name => $"<{name}á>" } });
    }

    private static string Get(LanguageTexts texts, string key, params (string, object)[] arguments)
    {
        string text = texts.Get(key, arguments, out string error);
        Assert.Null(error);
        return text;
    }

    [Theory]
    [InlineData(1, "Espada")]
    [InlineData(0, "Espadas")]
    [InlineData(3, "Espadas")]
    public void Get_WithACount_UsesItsPlural(int count, string expected)
    {
        Assert.Equal(expected, Get(Create(Texts), "item-Sword", ("count", count)));
    }

    [Theory]
    [InlineData(0, "Guante dorado")]
    [InlineData(1, "Guante dorada")]
    [InlineData(2, "Guante dorados")]
    public void Get_WithAGender_Agrees(int gender, string expected)
    {
        Assert.Equal(expected, Get(Create(Texts), "item-Gilded", ("item", "Guante"), ("gender", Genders[gender])));
    }

    [Fact]
    public void Get_AnAttribute_IsItsText()
    {
        LanguageTexts texts = Create(Texts);

        Assert.Equal("feminine", Get(texts, "item-Sword.gender"));
        Assert.Equal(GlyphEncoder.Encode("¡Una espada pesada!"), Get(texts, "item-Sword.description"));
    }

    [Fact]
    public void Get_BracketsAndColorCodes_AreKept()
    {
        LanguageTexts texts = Create(Texts);

        Assert.Equal("[Salir]", Get(texts, "leave"));
        Assert.Equal("[c:r f:AnsiRedBright]Fallaste[c:u] al robar [c:r f:1,2,3]x[c:u]", Get(texts, "failed", ("item", "[c:r f:1,2,3]x[c:u]")));
    }

    /// <summary>
    /// The symbols of the game are characters too: 'á' is also the glyph 225, which would become the glyph 160.
    /// </summary>
    [Fact]
    public void Get_EncodesTheTextButNotArgumentsNorFunctions()
    {
        LanguageTexts texts = Create(Texts);

        Assert.Equal($"Cuesta $5, m{(char)160}s <Hp{(char)225}>", Get(texts, "cost", ("price", 5)));
        Assert.Equal($"{(char)225} dorado", Get(texts, "item-Gilded", ("item", $"{(char)225}"), ("gender", "masculine")));
    }

    [Theory]
    [InlineData("Espada", "feminine", 'E', "una Espada feminine vowel")]
    [InlineData("Guante", "masculine", 'G', "un Guante masculine consonant")]
    public void Get_WithALocalizedName_GivesItsGenderAndInitial(string name, string gender, char initial, string expected)
    {
        LanguageTexts texts = Create("a = { $itemGender ->\n    [feminine] una\n   *[masculine] un\n} { $item } { $itemGender } { $itemInitial }");

        Assert.Equal(expected, Get(texts, "a", ("item", new LocalizedName(name, gender, initial))));
    }

    /// <summary>
    /// A text can include another, which uses the same arguments. Its accents must be encoded only once.
    /// </summary>
    [Fact]
    public void Get_ATextIncludingAnother_SharesTheArguments()
    {
        LanguageTexts texts = Create("inner = poción de { $name }\nouter = Robó { inner }");

        Assert.Equal($"{GlyphEncoder.Encode("Robó poción de ")}{(char)225}", Get(texts, "outer", ("name", $"{(char)225}")));
    }

    [Fact]
    public void Get_LargeNumbers_HaveNoSeparators()
    {
        Assert.Equal("Cuesta $1234567", Get(Create("cost = Cuesta ${ $price }"), "cost", ("price", 1234567)));
    }

    [Fact]
    public void Get_FilesWithWindowsLineEndings_ReadTheSame()
    {
        LanguageTexts windows = Create(Texts.Replace("\r\n", "\n").Replace("\n", "\r\n"));
        LanguageTexts unix = Create(Texts.Replace("\r\n", "\n"));

        Assert.Equal(Get(unix, "item-Sword", ("count", 2)), Get(windows, "item-Sword", ("count", 2)));
        Assert.Equal("first\nsecond", Get(Create("a =\r\n    first\r\n    second\r\n"), "a"));
    }

    [Fact]
    public void Get_WithoutAnArgument_DescribesTheError()
    {
        string text = Create(Texts).Get("failed", Array.Empty<(string, object)>(), out string error);

        Assert.Contains("$item", text);
        Assert.Contains("item", error);
    }

    [Fact]
    public void Get_WithDecimalsOrOtherObjects_Throws()
    {
        LanguageTexts texts = Create(Texts);

        Assert.Throws<ArgumentException>(() => texts.Get("cost", new (string, object)[] { ("price", 1.5f) }, out _));
        Assert.Throws<ArgumentException>(() => texts.Get("cost", new (string, object)[] { ("price", 1.5) }, out _));
        Assert.Throws<ArgumentException>(() => texts.Get("cost", new (string, object)[] { ("price", 1.5m) }, out _));
        Assert.Throws<ArgumentException>(() => texts.Get("cost", new (string, object)[] { ("price", new object()) }, out _));
        Assert.Throws<ArgumentException>(() => texts.Get("cost", new (string, object)[] { ("price", null) }, out _));
    }

    [Theory]
    [InlineData("leave", true)]
    [InlineData("item-Sword.gender", true)]
    [InlineData("only-attribute.title", true)]
    [InlineData("only-attribute", false)]
    [InlineData("item-Sword.other", false)]
    [InlineData("other", false)]
    [InlineData("other.gender", false)]
    public void Has_TellsWhetherTheTextOrAttributeExists(string key, bool expected)
    {
        Assert.Equal(expected, Create(Texts).Has(key));
    }

    [Fact]
    public void GetKeys_AreTheOnesOfTextsAndAttributes()
    {
        Assert.Equal(new[] { "cost", "failed", "item-Gilded", "item-Sword", "item-Sword.description", "item-Sword.gender", "leave", "only-attribute.title" },
                     Create(Texts).GetKeys().OrderBy(x => x, StringComparer.Ordinal));
    }

    [Fact]
    public void SeveralFiles_AreReadTogether()
    {
        LanguageTexts texts = Create("a = first", "b = second");

        Assert.Equal("first", Get(texts, "a"));
        Assert.Equal("second", Get(texts, "b"));
    }

    [Fact]
    public void FilesWithErrors_Throw()
    {
        Assert.Throws<LocalizationException>(() => Create("a = { $item"));
        Assert.Throws<LocalizationException>(() => Create("a = first\na = second"));
        Assert.Throws<LocalizationException>(() => Create("a = first", "a = second"));
    }
}
