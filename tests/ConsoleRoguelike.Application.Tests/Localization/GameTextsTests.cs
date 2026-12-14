using ConsoleRoguelike.Application.Localization;
using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Tests.Fixtures;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Application.Tests.Localization;

public class GameTextsTests
{
    private const string English = "language-name = English\nboth = Sword\nonly-english = Shield\nwith-argument = { $name }\nitem = Boots\n    .gender = plural";
    private const string Spanish = "language-name = Español\nboth = Espada\nwith-argument = { $name }\nitem = Botas";

    private readonly TestLogger _logger = new TestLogger();

    private static LanguageTexts CreateLanguage(string code, string file)
    {
        return new LanguageTexts(code, new[] { file }, GameTexts.CreateFunctions());
    }

    private GameTexts Create(string language = "es")
    {
        GameTexts texts = new GameTexts(new[] { CreateLanguage("es", Spanish), CreateLanguage("en", English) }) { Logger = _logger };
        texts.SetLanguage(language);
        return texts;
    }

    [Fact]
    public void SetLanguage_ChangesTheTexts()
    {
        GameTexts texts = Create("en");
        Assert.Equal("Sword", texts.Get("both"));

        texts.SetLanguage("es");

        Assert.Equal("es", texts.CurrentLanguage);
        Assert.Equal("Espada", texts.Get("both"));
    }

    [Fact]
    public void SetLanguage_ThatDoesNotExist_ThrowsAndKeepsTheCurrentOne()
    {
        GameTexts texts = Create();

        Assert.Throws<ArgumentException>(() => texts.SetLanguage("fr"));
        Assert.Equal("es", texts.CurrentLanguage);
    }

    [Fact]
    public void WithoutTheFallbackLanguage_Throws()
    {
        Assert.Throws<ArgumentException>(() => new GameTexts(new[] { CreateLanguage("es", Spanish) }));
    }

    [Fact]
    public void Languages_HaveTheirOwnNames()
    {
        GameTexts texts = Create();

        Assert.Equal(new[] { "en", "es" }, texts.Languages);
        Assert.Equal("English", texts.GetLanguageName("en"));
        Assert.Equal(GlyphEncoder.Encode("Español"), texts.GetLanguageName("es"));
    }

    [Fact]
    public void Get_MissingInTheLanguage_IsInEnglishAndLoggedOnce()
    {
        GameTexts texts = Create();

        Assert.Equal("Shield", texts.Get("only-english"));
        Assert.Equal("Shield", texts.Get("only-english"));
        Assert.Contains("only-english", Assert.Single(_logger.Messages));
    }

    [Theory]
    [InlineData("en")]
    [InlineData("es")]
    public void Get_MissingInEveryLanguage_TellsTheKey(string language)
    {
        Assert.Equal("[String other not found]", Create(language).Get("other"));
        Assert.Single(_logger.Messages);
    }

    [Fact]
    public void Get_WithoutAnArgument_IsLogged()
    {
        Create().Get("with-argument");

        Assert.Contains("with-argument", Assert.Single(_logger.Messages));
    }

    [Fact]
    public void ThrowOnProblems_ThrowsInsteadOfLogging()
    {
        GameTexts texts = Create();
        texts.ThrowOnProblems = true;

        Assert.Throws<LocalizationException>(() => texts.Get("only-english"));
        Assert.Throws<LocalizationException>(() => texts.Get("other"));
        Assert.Throws<LocalizationException>(() => texts.Get("with-argument"));
        Assert.Empty(_logger.Messages);
    }

    [Fact]
    public void GetGender_DoesNotUseTheGrammarOfTheFallbackLanguage()
    {
        Assert.Equal("plural", Create("en").GetGender("item"));
        Assert.Equal("none", Create("es").GetGender("item"));
        Assert.Empty(_logger.Messages);
    }

    [Fact]
    public void FormatDecimal_UsesTheLanguage()
    {
        Assert.Equal("1.50", Create("en").FormatDecimal(1.5, "0.00"));
        Assert.Equal("1,50", Create("es").FormatDecimal(1.5, "0.00"));
    }

    [Fact]
    public void Functions_ShowEveryResourceAndSkillSymbol()
    {
        foreach (CharacterResource resource in Enum.GetValues<CharacterResource>())
        {
            GameTexts texts = new GameTexts(new[] { CreateLanguage("en", $"a = Restores 5{{ RESOURCE(\"{resource}\") }}") });
            Assert.Equal($"Restores 5{GameIdentities.Instance.CharacterResourceIdentityProvider.Get(resource).GetColoredSymbolString()}", texts.Get("a"));
        }

        foreach (CharacterSkill skill in Enum.GetValues<CharacterSkill>())
        {
            GameTexts texts = new GameTexts(new[] { CreateLanguage("en", $"a = {{ SKILL(\"{skill}\") }} level") });
            Assert.Equal($"{GameIdentities.Instance.SkillIdentityProvider.Get(skill).GetSymbolString()} level", texts.Get("a"));
        }
    }

    [Fact]
    public void Instance_HasTheGamesLanguages()
    {
        Assert.Contains("en", GameTexts.Instance.Languages);
        Assert.Equal("English", GameTexts.Instance.GetLanguageName("en"));
    }
}
