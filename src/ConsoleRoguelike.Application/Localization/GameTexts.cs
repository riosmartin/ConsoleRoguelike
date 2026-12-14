using System.Reflection;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.Shared.Logging;

namespace ConsoleRoguelike.Application.Localization;

/// <summary>
/// Every text the player sees, in the chosen language. A text missing in it is shown in <see cref="FallbackLanguage"/>.
/// Texts are ready to be drawn by the game's font (<see cref="GlyphEncoder"/>), so they must never be saved or sent to other players.
/// </summary>
public class GameTexts
{
    public const string FallbackLanguage = "en";

    private const string FilesPrefix = "ConsoleRoguelike.Application.Files.Localization.";
    private const string LanguageNameKey = "language-name";
    private const string GenderAttribute = "gender";
    private const string NoGender = "none";

    public static readonly GameTexts Instance = new GameTexts(LoadLanguages());

    private readonly Dictionary<string, LanguageTexts> _languages;
    private readonly HashSet<string> _loggedProblems = new HashSet<string>();
    private LanguageTexts _current;

    /// <summary>
    /// Where each missing or wrong text is logged, once.
    /// </summary>
    public Logger Logger { get; set; } = new NullLogger();

    /// <summary>
    /// Makes missing and wrong texts throw a <see cref="LocalizationException"/> instead of being logged. The tests use it to find them.
    /// </summary>
    public bool ThrowOnProblems { get; set; }

    public string CurrentLanguage => _current.Code;

    /// <summary>
    /// The codes of the available languages.
    /// </summary>
    public IEnumerable<string> Languages => _languages.Keys.OrderBy(x => x, StringComparer.Ordinal);

    public GameTexts(IEnumerable<LanguageTexts> languages)
    {
        ArgumentNullException.ThrowIfNull(languages);
        _languages = languages.ToDictionary(x => x.Code);
        SetLanguage(FallbackLanguage);
    }

    //Each language is a folder of embedded files, so adding one doesn't need any code.
    private static List<LanguageTexts> LoadLanguages()
    {
        Assembly assembly = Assembly.GetExecutingAssembly();
        return assembly.GetManifestResourceNames()
                       .Where(x => x.StartsWith(FilesPrefix))
                       .GroupBy(x => x[FilesPrefix.Length..].Split('.')[0])
                       .Select(x => new LanguageTexts(x.Key, x.Select(name => ReadFile(assembly, name)), CreateFunctions()))
                       .ToList();
    }

    private static string ReadFile(Assembly assembly, string resourceName)
    {
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    /// <summary>
    /// What any text can call to show a coloured symbol: RESOURCE("Hp"), SKILL("RedMagic").
    /// </summary>
    public static Dictionary<string, Func<string, string>> CreateFunctions()
    {
        return new Dictionary<string, Func<string, string>>
        {
            { "RESOURCE", name => GameIdentities.Instance.CharacterResourceIdentityProvider.Get(Enum.Parse<CharacterResource>(name)).GetColoredSymbolString() },
            { "SKILL", name => GameIdentities.Instance.SkillIdentityProvider.Get(Enum.Parse<CharacterSkill>(name)).GetSymbolString() }
        };
    }

    public void SetLanguage(string code)
    {
        if (!_languages.TryGetValue(code, out LanguageTexts language))
            throw new ArgumentException($"There are no texts for the language '{code}'", nameof(code));

        _current = language;
    }

    /// <summary>
    /// The name of a language, written in that language.
    /// </summary>
    public string GetLanguageName(string code)
    {
        return Get(_languages[code], LanguageNameKey);
    }

    /// <param name="key">The key of a text, or the one of an attribute of a text: "item-Apple.description".</param>
    /// <param name="arguments">The values the text uses, by name: texts, integers and <see cref="LocalizedName"/>s. For decimals, see <see cref="FormatDecimal"/>.</param>
    public string Get(string key, params (string Name, object Value)[] arguments)
    {
        return Get(_current, key, arguments);
    }

    private string Get(LanguageTexts language, string key, params (string Name, object Value)[] arguments)
    {
        if (!language.Has(key))
        {
            ReportProblem($"The text '{key}' is missing in '{language.Code}'");
            language = _languages[FallbackLanguage];
            if (!language.Has(key))
                return $"[String {key} not found]";
        }

        string text = language.Get(key, arguments, out string error);
        if (error is not null)
            ReportProblem($"The text '{key}' has errors in '{language.Code}': {error}");
        return text;
    }

    /// <summary>
    /// The grammatical gender of a name, for the texts that agree with it. Each language has its own ones, so the fallback language isn't used:
    /// it is "none" when the current language doesn't give it.
    /// </summary>
    public string GetGender(string key)
    {
        string attributeKey = $"{key}.{GenderAttribute}";
        return _current.Has(attributeKey) ? Get(attributeKey) : NoGender;
    }

    /// <summary>
    /// A number with decimals as the current language writes it, to be used as an argument.
    /// </summary>
    public string FormatDecimal(double value, string format)
    {
        return value.ToString(format, _current.Culture);
    }

    private void ReportProblem(string problem)
    {
        if (ThrowOnProblems)
            throw new LocalizationException(problem);

        if (_loggedProblems.Add(problem))
            Logger.Warning(problem);
    }
}
