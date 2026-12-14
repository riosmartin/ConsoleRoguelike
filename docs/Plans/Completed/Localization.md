# Plan – Localization

**Status: finished.** Every step is implemented, reviewed and tested ([§8](#8-implementation-steps)). The result is described in [Architecture.md](../../Architecture.md) (§6.8), the [guide](../../Localization/Guide.md) and the [glossary](../../Localization/Glossary.md). Every decision is in [§9](#9-decisions).

Paths are relative to `src/`. See [Architecture.md](../../Architecture.md) for the existing systems.

## 1. Summary

| # | Topic | Approach |
|---|---|---|
| 1 | Framework | **Project Fluent**, through the `Linguini.Bundle` 0.11.0 package (§2). |
| 2 | Where texts live | One folder of `.ftl` files per language, embedded in the Application: `Files/Localization/en/` and `Files/Localization/es/`. |
| 3 | How code gets a text | `GameTexts.Instance.Get("log-item-bought", ("item", name), ("price", 120))`. It is a singleton like `GameIdentities`. |
| 4 | Identities | Keep glyphs, colours and descriptor types. Their texts become keys (`"NameKey": "item-BroadSword"`). |
| 5 | Parameters | Named arguments (`{ $damage }`). Resource and skill symbols are written in the text itself, `{ RESOURCE("Hp") }`, and work in every text. |
| 6 | Who produces text | Only the Application. GameRules, Demo, Multiplayer and Networking give codes, which the Application turns into text. |
| 7 | Accents | The font is ordered as code page 437, not Unicode, so texts are converted to glyph indexes. `Á Í Ó Ú` have to be drawn (§5). |
| 8 | Missing text | Falls back to English, and then to `[String key not found]`. Tests fail on both. |
| 9 | Languages | **Argentinian Spanish** (with "vos"), the default, and English. Chosen in the start menu and remembered. |
| 10 | Multiplayer | Each player sees the game in the language of their own game. |

**Size of the work:** 494 texts in the identity files (about 2,500 words), about 200 distinct texts written in the Application's code, and about 25 error messages from Multiplayer and the sessions.

## 2. Framework

The hard part isn't looking up a string. Spanish needs agreement: "Compraste **una** Espada de acero **dorada**", but "**unos** Guantes de acero **dorados**". Translators have to be able to express that without new C# for each language.

| # | Option | For | Against |
|---|---|---|---|
| 1 | **Fluent** (`Linguini.Bundle` 0.11.0, March 2026, MIT/Apache-2.0, has a net6.0 build) *(chosen)* | Made for localization. Plurals by language rules, selection by gender, and **attributes**, so an item carries its own gender next to its name. Plain text files with comments. Custom functions. Reports syntax errors and duplicate keys. | A small community package, still below 1.0. A new file format to learn. |
| 2 | SmartFormat 3.7.0 (December 2026, MIT, has a net6.0 build) | Very active. Plurals and selection. Could keep JSON files. | Only formats strings: files, fallback and item genders would be ours to write. Long conditions are hard to read inside a JSON string. |
| 3 | MessageFormat.NET 8.0.0 | ICU syntax, known by translation tools. | The current version has no net6.0 build, only .NET Standard, net8.0 and net10.0. Same gaps as SmartFormat. |
| 4 | NGettext 0.6.7 | The classic PO format, with many editors. | Last release in 2021. Plurals, but no gender selection. |
| 5 | .NET `.resx` | Nothing to install. | No plurals, no gender, no named arguments. |
| 6 | Fluent.Net 1.0.63 | Also Fluent. | Last release in 2024. Linguini is the more active implementation. |

Linguini was tried in a net6.0 prototype with this game's cases:

1. Plurals, item gender, and the two sentences above, rendered correctly.
2. SadConsole's colour codes (`[c:r f:...]`) and texts such as `[Salir]` pass through untouched.
3. The accent conversion applies to the translated text but not to the arguments, so symbols such as glyph 225 survive (§5).
4. `RESOURCE(...)` and `SKILL(...)` functions work.
5. A missing argument, a duplicate key and a syntax error are all reported, so tests can catch them.
6. A text with a plural takes about 3 µs, so screens can ask for texts whenever they draw.

It also showed two things to handle: Fluent's invisible direction marks must be turned off (the font would draw them), and decimals ignore the language (`1.5`), so they are formatted before being passed (`1,50`).

The package is used by a single class, `LanguageTexts`, so replacing it would not affect the rest of the game.

## 3. How the system works

```mermaid
graph LR
    FTL["Files/Localization/en, es<br/>*.ftl"] --> LT[LanguageTexts<br/>one per language]
    GE[GlyphEncoder<br/>á → glyph 160] --> LT
    LT --> GT[GameTexts.Instance]
    S[GameSettings<br/>settings.json] --> GT
    GT --> I[Identities and descriptors]
    GT --> UI[Screens, presenters, commands]
    I --> UI
```

New types, in `ConsoleRoguelike.Application/Localization`:

| # | Type | Responsibility |
|---|---|---|
| 1 | `GameTexts` | The only entry point: `Get(key, args)`, `GetGender(key)`, `FormatDecimal(value, format)`, `Languages`, `CurrentLanguage`, `SetLanguage(code)`. An attribute's text is also a key (`item-Apple.description`); `GetGender` gives the gender of a name, which has no fallback. Does the fallback to English and logs each missing key once, or throws in the tests (`ThrowOnProblems`). |
| 2 | `LanguageTexts` | Loads one language's files into a Fluent bundle. The only class that knows Linguini. |
| 3 | `GlyphEncoder` | Converts accented letters to the font's glyph indexes. |
| 4 | `GameSettings` | Reads and writes `settings.json`, next to the `saves` and `logs` folders. It only holds the language for now. |

The unused `StringProvider` is removed, since `GameTexts` does its job.

**Files.** The same names in each language, split by subject: `ui.ftl` (the screens of a game), `menus.ftl`, `creation.ftl`, `log.ftl`, `items.ftl`, `skills.ftl`, `characters.ftl`, `combat.ftl`, `world.ftl`, `conversations.ftl`, and `errors.ftl` (step 5).

**Keys.** A subject prefix, then the name of the C# type or enum value if there is one: `item-BroadSword`, `skill-RedMagic`, `conversation-page-GuardConversationHomePage`, `ui-menu-new-game`, `log-item-bought`.

**Adding a language** means adding a folder and any letters missing from the font. The available languages are found from the folders, and each one gives its own name (`language-name = Español`), so no code changes.

**Choosing the language.** A button in the start menu (`[I]`), which changes to the next language and is only there with more than one. The choice is saved in `settings.json`. Without a saved choice the game is in Spanish, whatever the language of Windows. It can't be changed during a game. The menu screens put their texts in their constructors and live as long as the application, so `ApplicationScreen` creates them again when the language changes. The screens of a game are created when it starts, so they need nothing, and no screen updates its texts while it is open.

## 4. Replacing the existing texts

### 4.1 Identities

The JSON keeps the presentation data, and each text becomes a key:

```json
"RawMeat": {
  "NameKey": "item-RawMeat",
  "DescriptionKey": "item-RawMeat.description",
  "UseOnSelfDescriptor": { "Type": "FoodDescriptor", "TemplateKey": "item-RawMeat.use" }
}
```

```ftl
item-RawMeat = { $count ->
    [one] Carne cruda
   *[other] Carnes crudas
}
    .gender = feminine
    .description = Un trozo de carne recién cortada...
    .use = Restaura { $foodRestoration }{ RESOURCE("Food") } y tiene un 10% de probabilidad de contagiar una enfermedad
```

`Name` and `Description` stay as properties of the identities, but ask `GameTexts` each time instead of storing the text. The code that reads `identity.Name` doesn't change, and changing the language doesn't need the identities to be loaded again.

Lists, such as what each skill level grants, are one text with a line for each element. Stats have no description yet, so their `DescriptionKey` is optional.

Some texts have no identity today and get one, following the project's convention:

1. `BodyPart`: the enum's name is printed today ("You equipped ... on MainHand"). New `BodyParts.json` and `BodyPartIdentity`.
2. The attribute descriptions, written in `CreationOverview`, move to `Attributes.json`.

### 4.2 Parametrized texts

Today each `Descriptor` replaces its own tokens with `string.Replace`, and the common ones (`{hp}`, `{food}`, the manas) only work inside descriptors. Log messages and footers build theirs with `$"..."`, which fixes the word order. They are replaced like this:

| # | Kind of value | Today | With Fluent |
|---|---|---|---|
| 1 | Computed by the game (damage, healing, price) | `{ScaledDamage}` + `Replace` | `{ $scaledDamage }`. The descriptor still computes it, and passes it as an argument. |
| 2 | Resource symbol with its colour | `{hp}`, `{redMana}`, or built by each presenter | `{ RESOURCE("Hp") }`, in any text |
| 3 | Skill symbol with its colour | Built by hand | `{ SKILL("RedMagic") }`, in any text |
| 4 | Symbols that depend on the object (a potion's manas) | `{manaSymbols}` | `{ $manaSymbols }`, an argument |
| 5 | Another localized name (item, character, damage type) | Interpolated | An argument, plus its gender when the sentence needs it |
| 6 | Amounts ("5 items", "3 Apples") | `{count} {Name}s` | A plural in the text |

`Descriptor` keeps its role and its type check. Instead of replacing tokens, each one returns its arguments:

```csharp
protected override (string, object)[] GetArguments(Character character, object element)
{
    SparkAbility sparkAbility = (SparkAbility)element;
    return new (string, object)[] { ("scaledDamage", sparkAbility.GetScaledDamage(character)) };
}
```

A log message goes from

```csharp
PrintMessage($"You bought a {itemName} for ${_evt.TotalBuyPrice}");
```

to

```csharp
PrintMessage(GameTexts.Instance.Get("log-item-bought", ("item", itemIdentity.GetLocalizedFullName(item)), ("price", _evt.TotalBuyPrice)));
```

```ftl
# en
log-item-bought = You bought { log-item-with-article } for ${ $price }
log-item-with-article = { $itemGender ->
    [plural] { $item }
   *[other] { $itemInitial ->
        [vowel] an { $item }
       *[other] a { $item }
    }
}
# es
log-item-bought = Compraste { log-item-with-article } por ${ $price }
log-item-with-article = { $itemGender ->
    [feminine] una
    [masculine-plural] unos
    [feminine-plural] unas
   *[masculine] un
} { $item }
```

Names of items, characters and body parts are passed as a `LocalizedName`, which gives the text three arguments: the name (`$item`), its gender (`$itemGender`) and whether it starts with a vowel (`$itemInitial`). The last two are **grammar arguments**: each language uses the ones it needs. In English, `.gender = plural` is only set on items such as Gloves and Boots, so they get no article. A text can include another, so the rule for the article is written once per language.

**Rule: a sentence is always one whole text.** Joining translated pieces is what breaks in other languages. Colours inside a sentence stay in the text, as in `You [c:r f:AnsiRedBright]failed[c:u] to steal...`.

### 4.3 Item names

The full name is built by applying the enchantment first and the material or fabric second. In Spanish that gives "Yelmo del Archimago de acero". Applying the **material first and the enchantment second** works in both languages:

| # | Item | English today | English after | Spanish |
|---|---|---|---|---|
| 1 | Steel, Archmage | Steel Helmet of the Archmage | *(same)* | Yelmo de acero del Archimago |
| 2 | Wood, Gilded | Wooden Gilded Long Sword | Gilded Wooden Long Sword | Espada larga de madera adornada |

The enchantment receives the item's gender ("adornado", "adornada", "adornados", "adornadas"). The same order is used in every language, so the English names in row 2 change, and the test that checks them is updated.

### 4.4 Texts from below the Application

Some messages the player sees are written in English by other projects, and some travel over the network, so a Spanish player would read the host's English:

| # | Source | Change |
|---|---|---|
| 1 | `GameServer`'s answers about characters (`CharacterChoiceResult.Error`) | A `CharacterChoiceError` enum instead of a text |
| 2 | Reasons for disconnecting ("The host left") | `Disconnect.Reason` carries a fixed code for the ones players see. An unknown one shows a general message. |
| 3 | `SaveGameFolder.IsValidName`, `SaveGameException` | A `SaveGameError` enum. The English message stays for the logs and the dedicated server. |
| 4 | The announced name of a hosted game ("Ana's game") | The host's name alone is sent, and the join screen writes the rest. A dedicated server's own name is shown as it is. |
| 5 | `MainScreen.PresentInvalidActionResult` | Shows class names today ("WalkAction failed with result OutOfRangeResult"). Each result gets a text, with a general one for the rest. The class names go to the log file. |

`ErrorTexts` turns all of these into texts. The details that come from Windows or .NET (why a connection failed, why a file can't be written) aren't shown any more, because their language can't be chosen: the player reads a translated reason, and the details go to the log file.

Logs, exceptions for developers, and saved data stay in English. Localized text must never be saved or sent, since it depends on the language and is already converted to glyphs.

### 4.5 What isn't translated

1. Names of people and places ("Rickard", random NPC names, player names).
2. Keys: `[B] Buy` becomes `[B] Comprar`, and the key is still B. Letters won't always match the word, but the controls are the same in every language.
3. The `[c:r ...]` colour codes and the names of C# types.

### 4.6 Mistakes fixed in the English texts

Corrected while the texts are moved, before translating them:

| # | Text | Today | Fixed |
|---|---|---|---|
| 1 | Mystic Augment's description | Rotting Feast's description | "Infuse a potion or wand with magical essence to improve its quality" |
| 2 | Daggers' description | "Decapitate your enemies with powerful slashes...", from Axes | "Find the gaps in your enemies' armor with quick and precise stabs. Applicable to all daggers" |
| 3 | Names of the road, tiled floor, signpost, door and fence tiles | "Water" | "Slight Road", "Tiled Floor", "Signpost", "Door", "Fence" |
| 4 | Spark's log message | "You casted Spark" | "You cast Spark" |
| 5 | Articles in the log | "a Apple", "a Gloves" | "an Apple", "Gloves" (§4.2) |
| 6 | Pants' description | "...protecting the chest area", from Vest | "A light armor for protecting the legs" |
| 7 | Great Flail and Great Staff's descriptions | A long dash, which the font doesn't have | " - " |
| 8 | Typos | "mutliple", "supress", "need to to strike" (Bows and Crossbows) | "multiple", "suppress", "need to strike" |
| 9 | Plurals in the item lists (step 4) | "3 Wand of Sparkss", "5 Raw Meats" | "3 Wands of Sparks", "5 Raw Meat" |
| 10 | Amounts of one item | "1 Items selected", "Carrying 1 Items" | "1 Item selected", "Carrying 1 Item" |
| 11 | Using or casting on an item | "[F] Cast on Item" in a screen, "[F] Cast on item" in another | "[F] Cast on item" in both |
| 12 | Spark's description | "Arcane damage", a type that doesn't exist | "Magical damage" |
| 13 | Morning Star | "Morning Star" | "Morgenstern", in both languages |
| 14 | The firewall note of the lobby | Its end went under the panel of the bans | A shorter text |
| 15 | Training of Heavy and Light Armor | "Slightly by avoiding attacks while wearing heavy armor", cut by its panel | "Slightly by avoiding attacks in heavy armor" |

## 5. Accents and the font

SadConsole draws each character using its code as the glyph index, and `DefaultFont.png` follows code page 437. So `á` (225) is drawn as `ß`, and `ñ` (241) as `±`.

| # | Characters | Situation |
|---|---|---|
| 1 | `á é í ó ú ü ñ Ñ É Ü ¿ ¡` | In the font, at other positions. `GlyphEncoder` converts them (`á` → 160, `ñ` → 164, `¿` → 168...). |
| 2 | `Á Í Ó Ú` | **Not in the font.** Needed by titles in capitals ("CREAR PERSONAJE" is fine, "ESTADÍSTICAS" isn't) and by words starting with them. |

The four missing letters go in the free positions 298–301 of `Fonts/DefaultFont.png`, drawn like the existing `É`, and are added to `GlyphReferences.txt`. The existing glyphs don't change.

**The conversion only applies to the text of the `.ftl` files, never to a finished string.** The game's own symbols are characters too (the Tool category is 226, which is also `â`), and converting them would draw the wrong glyph.

One consequence: after the conversion, `á` is character 160, which .NET treats as a space. `Trim()` on a localized text would remove a final `á`, so localized texts aren't trimmed. No code does it today.

## 6. Layout

**The UI doesn't change to fit the translations. The translations fit the UI.** No column, button, panel or position is resized or moved. Spanish is usually longer than English, and these places have a fixed size:

| # | Place | Width |
|---|---|---|
| 1 | Weight, condition, quality and value columns | 10 |
| 2 | Menu field titles | 12 |
| 3 | Titles of the details panel's values ("Avg. Condition :") | 24 |
| 4 | Menu buttons | 40 |
| 5 | One-line labels of the details panel | 46 |
| 6 | Pause, save and join request panels, lobby and join tables | The space up to the next text or the border |
| 7 | Descriptions and conversations, which wrap | The lines available in their panel |

The limit is the space of the container, not the length of the English word: "Cargar partida" is longer than "Load game", but fits in a button of 40. For each text with a limit:

1. Use the natural translation if it fits.
2. Otherwise, use a shorter synonym or a clear abbreviation ("Cond.").
3. If neither reads well, add it to `docs/Localization/PendingTranslations.md`, for you to propose the translation. Each entry is numbered and has the key, the English text, where it is shown, the maximum length, and the options considered. Until you answer, the game shows the best abbreviation that fits, so nothing is cut or overlaps.

The text files note the limit in a comment where there is one.

Item names are made of several texts, so their length can't be limited. In any item list, a name longer than its cell ends in "...", and the details panel shows it whole.

## 7. Tests

The existing UI tests check English texts in about 450 assertions, so they always choose English explicitly, since the game's default is Spanish. English is moved **word for word**, so those tests show whether the move broke anything. The only expected changes are the order of item names (§4.3), the fixed mistakes (§4.6), and the new texts of §4.1 and §4.4.

New tests:

1. Every language has exactly the same keys and attributes as English, except `.gender`, and no file has errors or duplicates.
2. Each text uses the same arguments and functions in every language, except the grammar arguments (`$...Gender`, `$...Initial`, `$count`).
3. Every key written in the code or in an identity file exists, and no key is unused.
4. Every enum value and Demo type with a text has it in every language. This extends `GameIdentitiesTests`.
5. `IdentityTemplatesTests` runs for every language, with no missing argument.
6. Every character of every file has a glyph in the font.
7. Every Spanish item has a gender, and names with each material, fabric and enchantment agree with it.
8. Texts with a limited size fit their container, in every language.
9. `GameTexts`: fallback, missing key, changing language. `GameSettings`: first run, and a broken file.
10. During tests a missing key throws instead of showing `[String key not found]`.

## 8. Implementation steps

Each step ends with every test passing and the game playable.

| # | Step | Content | Visible change |
|---|---|---|---|
| 1 | The system | The Linguini package, `GameTexts`, `LanguageTexts`, `GlyphEncoder`, the `RESOURCE` and `SKILL` functions, and their tests. The four new glyphs. **Complete.** | None |
| 2 | Identities | Texts move to `en/*.ftl`, identities and descriptors use keys, `BodyParts.json`, attribute descriptions, the order of item names, the mistakes of §4.6. **Complete.** | Body part names, item names, fixed texts |
| 3 | Log messages | Event presenters, commands, targeting states and the messages about players. **Complete.** | Articles and "You cast Spark" |
| 4 | Screens | Menus, lobby, character creation, inventory, trading, stealing, looting, skills, dialogs, game over. The window title. **Complete.** | The window title, the plurals in the lists, decimals written as the language does |
| 5 | Lower layers | Codes instead of texts (§4.4), keeping `GameProtocol.Version` at 2. **Complete.** | Clearer messages for invalid actions, connections and ports |
| 6 | Language setting | `GameSettings`, the start menu button. English stays the default until step 7. **Complete.** | The button, once there are two languages |
| 7 | Spanish | A short glossary first, `docs/Localization/Glossary.md` (skills, stats, materials, weapon names), for you to review. Then `es/*.ftl`, and `PendingTranslations.md` with the texts that don't fit (§6), for you to propose. Spanish becomes the default. **Complete.** | The game in Spanish |
| 8 | Final check | The game in a visible window, in Spanish, screen by screen, since accents and widths have to be seen. A multiplayer game with one player in each language, with hidden windows. **Complete**: the user reviewed the game, and the multiplayer game worked. | – |
| 9 | Documentation | Architecture.md (new section), Testing.md, and `docs/Localization/Guide.md`: how to add a text and a language. **Complete.** | – |

### Risks

| # | Risk | Mitigation |
|---|---|---|
| 1 | Linguini stops being maintained. | Only `LanguageTexts` uses it, and Fluent files work with other implementations. |
| 2 | A text in the code is missed and stays in English. | After step 4, a search for the remaining literals, and the review of step 8. |
| 3 | A translation doesn't fit. | A shorter wording, or the list of pending translations (§6). Never a UI change. Size tests and the visual check find the cases. |
| 4 | New content is added without its translation. | The tests of §7 fail, and players see English meanwhile. |
| 5 | Keeping the protocol version at 2 lets two incompatible builds connect. | The build fingerprint already refuses any other build when joining. Saves don't contain the messages that change. |

## 9. Decisions

| # | Question | Decision |
|---|---|---|
| 1 | Framework | Fluent, with the `Linguini.Bundle` package. |
| 2 | Which Spanish | Argentinian, with "vos" ("Elegí un personaje", "Escribí tu nombre"). The folder is `es` and decimals use a comma. |
| 3 | `Á Í Ó Ú` | Added to the font, at 298–301. |
| 4 | Protocol version | Stays at 2, so existing saves keep working. Localization doesn't change any game value. |
| 5 | Item names | One order for every language: material or fabric first, enchantment second (§4.3). |
| 6 | Mistakes in the current texts | Fixed in English before translating (§4.6). |
| 7 | Weapon names | Translated when there is a clear translation. Otherwise the original name stays. |
| 8 | HP and SP | Stay as "HP" and "SP". |
| 9 | Changing the language | Only in the start menu, and remembered. Nothing updates during a game. |
| 10 | Default language | Spanish. The player can switch to English. |
| 11 | Dedicated server | Its console stays in English. |
| 12 | Accents in player names | Not part of this work. Done separately. |
| 13 | Name of the game | "ConsoleRoguelike", not translated. The window title changes from "SadConsole Game" to it, and the start menu keeps "CONSOLE ROGUELIKE". |
| 14 | Translations that don't fit | The UI isn't changed. The text is shortened, or documented for the user to propose the translation (§6). |
| 15 | New English texts and articles | Approved as written in §4.6. |
| 16 | Default language during the work | English until the Spanish texts are finished (step 7). |
| 17 | Long item names | Shortened with "..." in every item list. Shorter words for Scouting, Arcanist and Hardleather. |
| 18 | Gender of "skill" | Masculine: "el skill". |

During the implementation, the user reviews:

1. The glossary, before the rest is translated (step 7).
2. The pending translations, if there are any (step 7).
3. The game in Spanish (step 8).
