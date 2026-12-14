using System.Text.RegularExpressions;
using ConsoleRoguelike.Application.Localization;

namespace ConsoleRoguelike.Application.Tests.Localization;

/// <summary>
/// The real files with the texts of every language, and the keys used by the identity files (Files/Identities/*.json) and the code.
/// </summary>
public class LanguageFilesTests
{
    private const string FilesPrefix = "ConsoleRoguelike.Application.Files.Localization.";
    private const string IdentitiesPrefix = "ConsoleRoguelike.Application.Files.Identities.";

    private static readonly Regex IdentityKey = new Regex("\"\\w+Key\": \"([^\"]+)\"");
    private static readonly Regex IncludedKey = new Regex("\\{ ([a-z][\\w.-]+) \\}");
    private static readonly Regex CodeKey = new Regex("\"((?:ui|menu|creation|log|error|inhabitant|language)-[\\w.-]+)\"");

    public static TheoryData<string> Files
    {
        get
        {
            TheoryData<string> files = new TheoryData<string>();
            foreach (string name in GetResourceNames(FilesPrefix))
            {
                files.Add(name);
            }
            return files;
        }
    }

    public static TheoryData<string> Languages
    {
        get
        {
            TheoryData<string> languages = new TheoryData<string>();
            foreach (string language in GameTexts.Instance.Languages)
            {
                languages.Add(language);
            }
            return languages;
        }
    }

    private static IEnumerable<string> GetResourceNames(string prefix)
    {
        return typeof(GameTexts).Assembly.GetManifestResourceNames().Where(x => x.StartsWith(prefix));
    }

    private static string Read(string resourceName)
    {
        using Stream stream = typeof(GameTexts).Assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private static LanguageTexts Load(string language)
    {
        return new LanguageTexts(language, GetResourceNames($"{FilesPrefix}{language}.").Select(Read), GameTexts.CreateFunctions());
    }

    private static HashSet<string> GetKeys(string language)
    {
        return Load(language).GetKeys().ToHashSet();
    }

    private static List<string> GetIdentityKeys()
    {
        return GetResourceNames(IdentitiesPrefix).SelectMany(x => IdentityKey.Matches(Read(x))).Select(x => x.Groups[1].Value).ToList();
    }

    private static HashSet<string> GetIncludedKeys(string language)
    {
        return GetResourceNames($"{FilesPrefix}{language}.").SelectMany(x => IncludedKey.Matches(Read(x))).Select(x => x.Groups[1].Value).ToHashSet();
    }

    private static string ReadCode()
    {
        DirectoryInfo directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(directory.FullName, "src", "ConsoleRoguelike.sln")))
        {
            directory = directory.Parent;
        }

        string separator = Path.DirectorySeparatorChar.ToString();
        IEnumerable<string> files = Directory.GetFiles(Path.Combine(directory.FullName, "src", "ConsoleRoguelike.Application"), "*.cs", SearchOption.AllDirectories)
                                             .Where(x => !x.Contains($"{separator}obj{separator}") && !x.Contains($"{separator}bin{separator}"));
        return string.Join("\n", files.Select(File.ReadAllText));
    }

    [Theory]
    [MemberData(nameof(Files))]
    public void EveryCharacter_CanBeDrawnByTheFont(string file)
    {
        Assert.Empty(Read(file).Where(x => !GlyphEncoder.CanEncode(x)).Distinct());
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public void EveryKeyOfTheIdentities_HasAText(string language)
    {
        List<string> identityKeys = GetIdentityKeys();

        Assert.NotEmpty(identityKeys);
        Assert.Empty(identityKeys.Except(GetKeys(language)));
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public void EveryKeyWrittenInTheCode_HasAText(string language)
    {
        List<string> codeKeys = CodeKey.Matches(ReadCode()).Select(x => x.Groups[1].Value).ToList();

        Assert.NotEmpty(codeKeys);
        Assert.Empty(codeKeys.Except(GetKeys(language)));
    }

    /// <summary>
    /// The genders aren't written anywhere: they are asked for with <see cref="GameTexts.GetGender"/>.
    /// </summary>
    [Theory]
    [MemberData(nameof(Languages))]
    public void EveryText_IsUsed(string language)
    {
        string code = ReadCode();

        List<string> unusedKeys = GetKeys(language).Except(GetIdentityKeys()).Except(GetIncludedKeys(language)).Where(x => !x.EndsWith(".gender") && !code.Contains($"\"{x}\"")).ToList();

        Assert.Empty(unusedKeys);
    }

    [Fact]
    public void TheGame_IsInEnglishAndSpanish()
    {
        Assert.Equal(new[] { "en", "es" }, GameTexts.Instance.Languages);
    }

    /// <summary>
    /// The genders depend on the language, and a language can have texts of its own to include in others (its articles, for example).
    /// </summary>
    [Theory]
    [MemberData(nameof(Languages))]
    public void EveryLanguage_HasTheSameTexts(string language)
    {
        HashSet<string> english = GetKeys("en").Where(x => !x.EndsWith(".gender")).ToHashSet();
        HashSet<string> keys = GetKeys(language).Where(x => !x.EndsWith(".gender")).ToHashSet();

        Assert.Empty(english.Except(keys).Except(GetIncludedKeys("en").Except(GetIncludedKeys(language))));
        Assert.Empty(keys.Except(english).Except(GetIncludedKeys(language)));
    }

    /// <summary>
    /// The values and symbols of each text, also the ones of the texts it includes. What only serves the grammar depends on the language.
    /// </summary>
    [Theory]
    [MemberData(nameof(Languages))]
    public void EveryLanguage_UsesTheSameValues(string language)
    {
        Dictionary<string, string> english = ReadTexts("en");
        Dictionary<string, string> texts = ReadTexts(language);
        List<string> different = english.Keys.Intersect(texts.Keys)
                                        .Where(x => !GetValues(english, x).SetEquals(GetValues(texts, x)))
                                        .Select(x => $"{x}: {string.Join(", ", GetValues(english, x))} / {string.Join(", ", GetValues(texts, x))}")
                                        .ToList();

        Assert.NotEmpty(english);
        Assert.Empty(different);
    }

    private static Dictionary<string, string> ReadTexts(string language)
    {
        Dictionary<string, string> texts = new Dictionary<string, string>();
        string id = null;
        string key = null;
        foreach (string line in GetResourceNames($"{FilesPrefix}{language}.").SelectMany(x => Read(x).Split('\n')))
        {
            Match text = Regex.Match(line, @"^([a-z][\w-]*) =");
            Match attribute = Regex.Match(line, @"^    \.([\w-]+) =");
            if (text.Success)
                key = id = text.Groups[1].Value;
            else if (attribute.Success)
                key = $"{id}.{attribute.Groups[1].Value}";

            if (key is not null && !line.StartsWith("#"))
                texts[key] = texts.GetValueOrDefault(key) + line + "\n";
        }
        return texts.Where(x => !x.Key.EndsWith(".gender")).ToDictionary(x => x.Key, x => x.Value);
    }

    private static HashSet<string> GetValues(Dictionary<string, string> texts, string key)
    {
        HashSet<string> values = Regex.Matches(texts[key], @"\$(\w+)|(?:RESOURCE|SKILL)\(""\w+""\)").Select(x => x.Value)
                                      .Where(x => x != "$count" && x != "$gender" && !x.EndsWith("Gender") && !x.EndsWith("Initial")).ToHashSet();
        foreach (string included in IncludedKey.Matches(texts[key]).Select(x => x.Groups[1].Value))
        {
            values.UnionWith(GetValues(texts, included));
        }
        return values;
    }
}
