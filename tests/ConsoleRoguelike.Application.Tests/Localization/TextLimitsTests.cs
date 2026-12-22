using System.Text.RegularExpressions;
using ConsoleRoguelike.Application.Localization;
using ConsoleRoguelike.Application.Utils;

namespace ConsoleRoguelike.Application.Tests.Localization;

/// <summary>
/// The texts of every language, with long values, fit where the game shows them: the screens aren't changed to fit a translation.
/// It also checks that every text can be written, since each one gets every value it may use.
/// </summary>
public class TextLimitsTests
{
    private const string PlayerName = "ABCDEFGHIJKLMNOPQRST";
    private const string CharacterName = "ABCDEFGHIJKLMNOP";
    private const int MaxDescriptionRows = 6;

    private static readonly LocalizedName Name = new LocalizedName("Nombre", "masculine", 'N');

    //A text with other values needs them here.
    private static readonly (string, object)[] Arguments =
    {
        ("slot", 9), ("key", "Page Down"), ("ammo", "Virote"), ("range", 10), ("hit", "99.9"), ("crit", "99.9"), ("expectedDamage", "999.9"),
        ("tool", "Pico de hierro"), ("condition", 99), ("min", 30),
        ("hours", 24), ("time", "23:59"), ("day", 999), ("percent", 100),
        ("ability", "Chispa"), ("buff", "Descarga de adrenalina"), ("address", "255.255.255.255"), ("announcement", "x"), ("attacker", Name), ("available", 99), ("bodyPart", Name), ("bodyParts", "Legs"), ("capacity", 8), ("chance", "100"), ("absorption", "100"), ("absorbed", 999), ("parry", "99"), ("block", "99"),
        ("character", Name), ("cost", "99"), ("count", 99), ("damage", 999), ("damageType", "Phantasmal"), ("detection", 999), ("effect", "x"), ("food", 99), ("foodRestoration", 99), ("gender", "masculine"),
        ("gold", 99999), ("headstone", "x"), ("healing", 99), ("heroGold", 99999), ("inhabitant", "x"), ("item", Name), ("itemName", "x"), ("language", "Portuguese"), ("level", 999), ("mana", 99),
        ("manaRestoration", 99), ("manaSymbol", "x"), ("manaGains", "3x, 7x, 12x, 0x"), ("manaSymbols", "xxxx"), ("shortcut", "T"), ("max", 99), ("maxHealing", 99), ("message", "x"), ("minHealing", 99), ("name", "x"), ("performer", Name), ("player", PlayerName),
        ("points", 99), ("port", 65535), ("price", 99999), ("quality", 99), ("qualityImprovement", 99), ("quantity", 99), ("reason", "x"), ("resistance", "Phantasmal Resistance"), ("resource", "x"),
        ("resurrected", Name), ("bonus", 100), ("craftable", 99), ("crafter", CharacterName), ("items", "Ajo"), ("known", 99), ("missing", "Lingotes de un metal"),
        ("provider", "Antorcha"), ("providers", "x"), ("recipe", "Varita de chispas"), ("recipes", "Guiso de carne"), ("rounds", 300), ("remaining", 300), ("skill", "Armas contundentes"), ("speed", 3), ("skills", "Espadas 15"), ("use", "-10 de estado"), ("save", new string('S', 40)), ("scaledDamage", 999), ("stealing", "999"), ("target", Name), ("total", 99999), ("traderGold", 99999), ("value", 999), ("weight", "999.99"), ("xp", 99)
    };

    private static readonly (string Keys, int Max)[] Limits =
    {
        ("menu-back|menu-start-.*|menu-.*-confirm|menu-waiting-cancel|menu-lobby-(start|ready|not-ready|create-character|edit-character|choose-character|leave)", 38),
        ("menu-host-different-versions-.*", 38),
        ("menu-name", 6),
        ("menu-address|menu-port", 12),
        ("menu-join-(in-lobby|playing)", 14),
        ("menu-join-game-of.*", 34),
        ("menu-lobby-state-.*", 10),
        ("menu-lobby-(choosing|away)", 24),
        ("menu-lobby-(loaded-note|addresses|firewall)", 78),
        ("menu-lobby-(bans|no-bans|bans-keys)", 52),
        ("menu-requests-(none|more|keys)", 48),
        ("menu-pause-.*", 60),
        ("menu-save-.*|menu-saved|menu-saving|error-save-.*", 58),
        ("creation-tab-.*", 34),
        ("creation-create", 38),
        ("creation-discard|creation-back", 18),
        ("creation-(attribute-points|skill-points|trade-summary)", 96),
        ("creation-keys-.*|creation-.*-question|error-choice-.*", 154),
        ("creation-(value|maximum)", 10),
        ("ui-character-(none|hostile|away|dead)|ui-turn-(hero|waiting)|faction-.*", 22),
        ("ui-look-(no-inhabitant|items)|tile-.*", 22),
        ("ui-attack-preview-.*", 22),
        ("log-game-waiting|log-party-taken|log-target-moved|log-player-left-continuous|log-time-.*|log-speed-.*", 149),
        ("ui-turn-queued|time-mode-.*|ui-speed", 22),
        ("ui-time-switch", 20),
        ("menu-lobby-living-needed", 154),
        ("ui-game-over-(main-menu|lobby)|ui-switch-.*", 38),
        ("ui-column-(weight|condition|quality|value|steal|buy-price|sell-price)|ui-not-applicable", 10),
        ("ui-equipped-mark", 3),
        ("ui-buy|ui-sell", 12),
        ("ui-item-(weight|condition|quality|value|average-condition|average-quality)", 24),
        ("ui-(item|items|ability|skill|details|no-item|drop|equip|unequip|move|use|cast|pick|steal|buy|sell)(-.*)?", 46),
        ("item-category-.*", 44),
        ("skill-[A-Za-z]*|ability-[A-Za-z]*", 42),
        ("skill-.*\\.(leveling-benefits|trained-by)|on-hit-effect-.*\\.effect", 46),
        ("ui-switch-to-(withdraw|deposit)|ui-(deposit|withdraw)-gold", 22),
        ("ui-deposit|ui-withdraw", 46),
        ("ui-gold-confirm", 18),
        ("ui-map-board-.*", 60),
        ("ui-rest-(duration|price|wake|recovery)", 52),
        ("ui-rest-confirm", 25),
        ("ui-crafting-new", 8),
        //It can take two rows.
        ("ui-crafting-learn-by-skill", 80),
        ("ui-crafting-(nothing-selected|empty|category-.*|makes|quality|requires|uses|needs.*|nearby|spent|craft|queued|missing|not-enough-resources|learn-by-reading|skill-level)", 46),
        ("ui-crafting-(cheapest|most-valuable|.*-unknown|only-craftable-.*)", 46),
        ("crafting-source-[A-Za-z]*", 12),
        ("crafting-source-.*\\.providers", 36),
        ("ingredient-group-.*", 32),
        ("recipe-category-[A-Za-z]*", 42),
        ("conversation-choice-.*", 60)
    };

    //Titles of screens and footers, which are over the borders or have a whole line.
    private static readonly Regex WithoutLimit = new Regex("^(.*-title|.*-footer)$");

    public static TheoryData<string> Languages => LanguageFilesTests.Languages;

    private static Dictionary<string, string> WriteAll(string language)
    {
        string prefix = $"ConsoleRoguelike.Application.Files.Localization.{language}.";
        IEnumerable<string> files = typeof(GameTexts).Assembly.GetManifestResourceNames().Where(x => x.StartsWith(prefix)).Select(x =>
        {
            using StreamReader reader = new StreamReader(typeof(GameTexts).Assembly.GetManifestResourceStream(x));
            return reader.ReadToEnd();
        });
        LanguageTexts texts = new LanguageTexts(language, files.ToList(), GameTexts.CreateFunctions());

        Dictionary<string, string> written = new Dictionary<string, string>();
        foreach (string key in texts.GetKeys())
        {
            string text = texts.Get(key, Arguments, out string error);
            Assert.True(error is null, $"{key}: {error}");
            written.Add(key, StringParsing.Parse(text).String);
        }
        return written;
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public void Texts_FitWhereTheyAreShown(string language)
    {
        Dictionary<string, string> texts = WriteAll(language);
        List<string> tooLong = new List<string>();
        foreach ((string keys, int max) in Limits)
        {
            Regex pattern = new Regex($"^({keys})$");
            foreach ((string key, string text) in texts.Where(x => pattern.IsMatch(x.Key) && !WithoutLimit.IsMatch(x.Key)))
            {
                tooLong.AddRange(text.Split('\n').Where(x => x.Length > max).Select(x => $"{key} has {x.Length} of {max}: {x}"));
            }
        }

        Assert.Empty(tooLong);
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public void Descriptions_FitInTheDetails_AndConversationsInTheirPanel(string language)
    {
        Dictionary<string, string> texts = WriteAll(language);

        Assert.Empty(texts.Where(x => x.Key.EndsWith(".description") && x.Value.SplitElegantly(40).Count > MaxDescriptionRows).Select(x => x.Key));
        Assert.Empty(texts.Where(x => x.Key.StartsWith("conversation-page-") && x.Value.SplitElegantly(39).Count > 8).Select(x => x.Key));
    }

    /// <summary>
    /// In Spanish, whose names are longer, with the longest values of each kind.
    /// </summary>
    [Fact]
    public void SpanishLines_MadeOfSeveralTexts_FitInTheirPanels()
    {
        Dictionary<string, string> texts = WriteAll("es");
        string Equippable(string first, string second) => $"[Equipable en {texts[$"body-part-{first}"]}, {texts[$"body-part-{second}"]}]";

        Assert.Equal("[Equipable en Legs]", texts["ui-item-equippable"]);
        Assert.InRange(Equippable("MainHand", "OffHand").Length, 1, 46);
        Assert.InRange(Equippable("LeftFinger", "RightFinger").Length, 1, 46);
        Assert.All(texts.Where(x => x.Key.StartsWith("stat-")), x => Assert.InRange($"+100,25 {x.Value}".Length, 1, 46));
        Assert.InRange($"{texts["inhabitant-Hero"]} {CharacterName}".Length, 1, 22);
        Assert.InRange($"Juega {CharacterName}".Length, 1, 22);
    }

    /// <summary>
    /// A source that is missing says what gives it in a single row, under its name if they don't fit together.
    /// </summary>
    [Theory]
    [MemberData(nameof(Languages))]
    public void WhatGivesASource_FitsInARowOfTheCraftingDetails(string language)
    {
        Dictionary<string, string> texts = WriteAll(language);
        string needs = texts["ui-crafting-needs"];

        Assert.All(texts.Where(x => x.Key.EndsWith(".providers")), x => Assert.InRange(needs.Length - 1 + x.Value.Length, 1, 45));
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public void Announcements_FitInALineOfTheLog(string language)
    {
        Dictionary<string, string> texts = WriteAll(language);
        int lineLength = texts["log-announcement"].Length - Name.Text.Length - 1 + $"{texts["inhabitant-TownCrier"]} Tobias".Length;

        //The log starts each message with "- ".
        Assert.All(texts.Where(x => x.Key.StartsWith("announcement-")), x => Assert.InRange(x.Value.Length + lineLength + 2, 1, 151));
    }
}
