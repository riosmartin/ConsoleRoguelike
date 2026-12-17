# Localization guide

How to add texts and languages. How the system works is in [Architecture.md §6.8](../Architecture.md).

The texts are in `src/ConsoleRoguelike.Application/Files/Localization/`, with a folder for each language (`en`, `es`) and the same files in each one:

| # | File | Texts |
|---|---|---|
| 1 | `ui.ftl` | The screens of a game: titles, columns, details, actions |
| 2 | `menus.ftl` | The menus, the lobby, loading and saving |
| 3 | `creation.ftl` | Creating or choosing a character |
| 4 | `log.ftl` | The messages of the log |
| 5 | `errors.ftl` | Problems with saves, the server and connections |
| 6 | `items.ftl` | Items, categories, materials, fabrics, enchantments, recipe categories, crafting sources, ingredient groups |
| 7 | `skills.ftl` | Skills and abilities |
| 8 | `characters.ftl` | Attributes, resources, stats, body parts, factions, characters |
| 9 | `combat.ftl` | Damage types, resistances, on hit effects |
| 10 | `world.ftl` | Tiles, borders, signposts |
| 11 | `conversations.ftl` | Pages and choices of the conversations |
| 12 | `misc.ftl` | What has an identity in `Misc.json`, like the turn |

The format is [Fluent](https://projectfluent.org/fluent/guide/).

## Adding a text

1. Choose a key with the prefix of its file (`ui-`, `menu-`, `creation-`, `log-`, `error-`).
2. Write it in **every** language:

   ```ftl
   # en/log.ftl
   log-door-opened = You opened the door
   # es/log.ftl
   log-door-opened = Abriste la puerta
   ```
3. Use it: `GameTexts.Instance.Get("log-door-opened")`. Write the whole key in the code, without building it from pieces, so the tests can find it.
4. If its place has a fixed size, write the maximum in a comment and add it to `TextLimitsTests`.

## Values

```csharp
GameTexts.Instance.Get("log-trap-hit", ("damage", 5), ("weight", GameTexts.Instance.FormatDecimal(1.5, "0.00")))
```

```ftl
log-trap-hit = The trap dealt { $damage } damage{ RESOURCE("Hp") }
```

1. Values are texts, integers or `LocalizedName`s. Decimals go through `FormatDecimal`.
2. Symbols of resources and skills are written in the text: `{ RESOURCE("Hp") }`, `{ SKILL("Swords") }`. The names are the ones of the enums.
3. A new value also needs an example in `TextLimitsTests.Arguments`.
4. Amounts use the plural of the language:

   ```ftl
   ui-items-selected = { $count ->
       [one] { $count } Item selected
      *[other] { $count } Items selected
   }
   ```

## Names inside sentences

Pass items, characters and body parts as a `LocalizedName`, so each language can agree with them:

```csharp
GameTexts.Instance.Get("log-item-broken", ("item", itemIdentity.GetLocalizedFullName(item)))
```

The text can use `$item`, `$itemGender` and `$itemInitial`. For the article of an item, include the text that has it: `You broke { log-item-with-article }`. In Spanish there are also `log-the-character` (for `$character`), `log-to-target` (for `$target`), `log-on-body-part` and `log-off-body-part` (for `$bodyPart`).

The gender is written next to each name (`.gender`):

| # | Language | Genders |
|---|---|---|
| 1 | Spanish | `masculine`, `feminine`, `masculine-plural`, `feminine-plural`. `feminine-un` for feminine names with "un" ("un Hacha"). `person` for players, named without an article because their gender isn't known. |
| 2 | English | Only `plural`, for the names without an article ("You bought Gloves"). |

## Adding content

The identity JSON has the keys, and the texts go in the language files. For an item:

```json
"Halberd": {
  "NameKey": "item-Halberd",
  "DescriptionKey": "item-Halberd.description"
}
```

```ftl
item-Halberd = { $count ->
    [one] Alabarda
   *[other] Alabardas
}
    .gender = feminine
    .description = ...
```

1. A material, fabric or enchantment needs the text that adds it to the name of an item. In Spanish, an adjective needs its four endings, as `enchantment-GildedEnchantment` has.
2. Use the words of the [glossary](Glossary.md), and add the new ones to it.
3. If a translation doesn't fit its place and can't be shortened well, add it to [PendingTranslations.md](PendingTranslations.md). The screens aren't changed to fit a translation.

## Adding a language

1. Create a folder with its code (`pt`, for example) and copy the files of another language into it. The folder is found without changing any code, and the button of the start menu goes through every language.
2. Translate the texts, starting with `language-name`, in its own language.
3. Choose its genders, and write them in the names and in the texts that use them. A language can have texts of its own to include in others.
4. Add the letters the font lacks: draw them in free positions of `Fonts/DefaultFont.png`, and add them to `GlyphEncoder` and `GlyphReferences.txt`.
5. Update the two tests that know how many languages there are: `LanguageFilesTests.TheGame_IsInEnglishAndSpanish` and `LanguageSettingTests.Language_IsChangedAtOnce_KeptInTheSettings_AndChangedBack`. The other ones run for the new language by themselves.

## Rules

1. **A sentence is one whole text.** Don't join translated pieces in the code: the order changes between languages.
2. **Don't save texts nor send them to other players.** Send a code or a name, and let each game write its text.
3. **Don't write accented letters between quotes** inside braces (`{ "á" }`): they aren't converted to the font, and another character is drawn.
4. **Don't `Trim()` a text**: the glyph of `á` counts as a space in .NET.
5. **The keys of the keyboard are the same in every language**: `[B] Buy`, `[B] Comprar`.

## When a test fails

| # | Test | Meaning |
|---|---|---|
| 1 | `EveryKeyWrittenInTheCode_HasAText`, `EveryKeyOfTheIdentities_HasAText` | A key has no text in that language |
| 2 | `EveryText_IsUsed` | A text isn't used any more, or its key is built from pieces |
| 3 | `EveryLanguage_HasTheSameTexts` | A text was added to one language only |
| 4 | `EveryLanguage_UsesTheSameValues` | A translation forgot a value or a symbol |
| 5 | `EveryCharacter_CanBeDrawnByTheFont` | A character isn't in the font, such as a long dash or an ellipsis |
| 6 | `Texts_FitWhereTheyAreShown`, `Descriptions_FitInTheDetails_AndConversationsInTheirPanel` | A text is too long for its place |
