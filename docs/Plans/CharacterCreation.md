# Character creation plan

## Player flow

| Entry point | Flow |
| --- | --- |
| New single-player game | Open the creator on Overview. **Create!** validates the draft, starts the local game, and spawns that character in the generated world. Leaving the creator discards the draft after confirmation and returns to the start menu. |
| Load single-player game | Resume with the saved character, inventory, and gold. |
| Host or join a fresh multiplayer lobby | The host and each approved guest open the same creator. **Create!** submits that player's draft and returns to the lobby on acceptance. Guests mark themselves ready. Start requires an accepted character for every connected player, including the host, and readiness from each guest. |
| Host or join a saved multiplayer world | Open a picker for the original party. Automatically select the returning player's last character if it is free. Any player can select any free character, with no approval from the host or previous player. Show claimed characters and their current players. |
| Reconnect to a running game | Restore control of the assigned character and send the current world snapshot. Character selection happens in the pre-game lobby. |
| Game over when the whole party dies | End the game. Continuing from the game-over screen returns single-player to the main menu and multiplayer to a fresh lobby with the connected players. Starting another world requires new drafts. |

The lobby displays each player's lobby name, selected character, and readiness. A pending submission keeps the draft visible until the server responds. An accepted draft can be reopened for editing before Start, which clears readiness and requires resubmission. A rejected choice or draft shows the reason and keeps the player in the relevant screen.

## Application screens and input

Add a character creation screen under `Application/Screens` and let `ApplicationScreen` switch between it, the lobby, and the game. Use `MarginContainer`, SadConsole controls, the existing list and details layouts, and the game's glyphs, colors, and identity descriptions. Put four clickable tabs across the full width of the content area at the top, in the order **Overview · Skills · Equipment · Create!**. Highlight the active tab and preserve each tab's selection and scroll position when switching. Add keyboard row focus and activation to the reused lists where needed. Mouse and keyboard should drive the same selection and details callbacks.

| Input | Behavior |
| --- | --- |
| `Q` / `E` or click a tab | Move one tab left or right, or open the clicked tab directly. Stop at either end. |
| `Tab` / `Shift+Tab` | Move focus between lists, controls, and buttons. Show keyboard focus with the existing selection colors. |
| `Up` / `Down`, click or mouse wheel | Navigate the active list and view details. `Enter` or the row's expand control opens nested rows where applicable. |
| `Left` / `Right` on an attribute or skill, or click `−` / `+` | Refund or spend one point. Show the remaining budget beside the list. |
| `Enter` on a focused button, or click it | Activate the same action through either input method. |
| Typing in the name field | Give typed letters, including `Q` and `E`, and caret keys to the textbox. `Tab` leaves the field and restores tab shortcuts. |
| `Esc` | Leave text editing first. Outside text editing, go back with a confirmation if this would discard changes. |

1. **Overview.** List Name, Attributes, and Stats on the left. The right panel describes the selected row using the attribute and stat identity providers. The name reflects the Create! field. Activating the Name row takes the player to the textbox. Attributes have 10 points. Stats are read-only and refresh from the draft character after each accepted change.
2. **Skills.** Reuse the skill tree and its details. Adjust skill rows using the separate 30-point budget and keep ability rows available for inspection. Show the resulting skill level and refresh descriptions that depend on the character. Casting and cast prompts belong to gameplay.
3. **Equipment.** Present **Buy** and **Sell** views inside the tab with a balance and the usual item list, stack, and details behavior. Provide click targets and keyboard focus for switching views, selecting individual items or quantities, and confirming a trade. The same offer price feeds the column, details panel, affordability check, and transaction.
4. **Create!** Center a name textbox and **Create!** button. Limit the name to 16 characters, trim it, and show validation errors below the controls. Focus the offending field or provide a direct way to return to the tab that needs attention. Prevent repeated submissions while a start or character request is pending.

### Sharing UI between creation and gameplay

Start by composing the existing `SkillsListScreen`, `ListDetailsScreen`, item lists, and details writers inside separate creation and gameplay screens. Extract a passive panel for either feature if both screens still need to build the same list/details layout, synchronize selection, or refresh rows. Pass the panel its character, data, and selection callbacks. Keep any shared price presentation supplied by the caller. A panel can handle local row navigation and expansion without knowing about the game session or the phase.

Keep `SkillsScreen`, `BuyScreen`, and `SellScreen` as gameplay entry points with their own casting, live trade actions, and close shortcuts. Do not subclass those concrete screens for creation. Their input handlers and `RootScreen` dependencies make overriding them depend on gameplay behavior. A common base is worthwhile only if both screens need the same passive layout and lifecycle. Avoid adding a creation mode to gameplay input handlers.

Give the creation screen sole ownership of `Q`, `E`, and `Esc` outside text editing. Route remaining input only to the active tab, including its list and buttons. None of the embedded creation panels carries a gameplay exit or shop-switch shortcut. `Q` in the Skills tab moves to Overview, and `Q` in either Equipment view moves to Skills. The Equipment tab switches between Buy and Sell with its own focusable controls.

## Character rules and Demo content

Use a real `PlayerCharacter` as the draft. Create a clean Demo `Hero` once and keep it off the map until Start. Put point accounting and starter transactions in GameRules so the Application preview and server validation can use the same rules. Track purchased stock and allocated points separately from derived character values. Each edit validates first, then calls the existing `AlterAttribute` or `AlterBaseSkill` methods. This lets the leveling handlers update stats and resource maxima immediately. Refunding restores a point only if it was allocated in the draft. Apply the validated name through a controlled character rename operation, with the same character ID throughout the draft.

Split the production path in `WorldGenerator` so it can place a prepared roster near the current starting position and initialize the turn queue and visibility. The current generator gives its preset hero bonus magic, modified equipment, and extra mana. Use the normal Hero constructor for a clean baseline and derive bonuses from the selected build. When the final build is committed to a new world, fill every resource to its derived maximum, including HP, SP, food, and unlocked mana. Put purchases in inventory for the player to equip during play. Reuse the current spawn path and handle insufficient free tiles before entering play.

Create a Demo starter catalog from the registered concrete item types and their construction rules. Use the cheapest valid material or fabric for each applicable type. The current lowest multipliers are Wood and Cloth. Roll one catalog per new lobby under server control and give each player their own stock and balance from it, so everyone sees the same offers and prices. Use the same factory in single player. Keep offer IDs and stock stable across tab switches and buy/sell operations. Keep the catalog out of the world save.

| Stock | Quantity |
| --- | --- |
| Each weapon and armor type | 1 each |
| Random compatible items with an Uncommon enchantment | 10 total |
| Random compatible items with a Rare enchantment | 3 total |
| Each potion and wand type | 3 each |
| Each food type | 5 each |

Create every item at 100% condition and 50% quality. Filter eligible item/enchantment pairs to the exact rarity before sampling. The current general-purpose enchantment selector can fall back to a lower rarity, and the current Rare enchantment applies to armor. The starter catalog excludes scrolls.

Start with 500 gold. Lock each offer's price to the fully adjusted item value, including material or fabric, enchantment, condition, and quality. Use `Item.Value` once construction has applied the material and enchantment value changes to `BaseValue`. The armor constructors already apply their material or fabric price adjustment, while the shared weapon constructors apply material to damage and leave `BaseValue` unchanged. Apply the missing material adjustment once in starter item construction before enchanting. Use the locked offer price for purchases and full refunds without Persuasion, Bartering, Charisma, or normal shop multipliers. Only items bought from this draft shop can be returned, and a return restores the original offer and stock count. Validate the entire purchase or return before changing gold or inventory. Carry the bought items and unspent gold into the game.

## Multiplayer, world state, and saves

1. **Separate player identity from character identity.** Use the character entity GUID for selection and control. Save a mapping from the existing case-insensitive lobby name to the last played character GUID for automatic selection. Treat the mapping as a preference. Any joining player who reaches the saved lobby can choose any unclaimed character, regardless of who played it before. If automatic selection finds the character already claimed, leave the picker open. Existing connection admission applies to entering the lobby. The picker requires no separate approval.
2. **Add lobby messages and validation.** Extend `GameProtocol`, `GameClient`, and `GameServer` for a roster, starter offers, draft submission, character selection, and explicit acceptance or rejection. A submission carries a name, allocations, and selected offer IDs or quantities. The server reconstructs the character from its own content and offers, including inventory, gold, and derived stats. Validate the sender, lobby phase, draft revision, name, both budgets, stock counts, and balance. Keep processing network results on the game thread in `ApplicationScreen` even while the creator is open.
3. **Make character claims exclusive.** Process selections and Start serially on the server. The first valid claim wins. If another player selects that character, show “Each player needs their own character. This character is already selected.” Keep their last accepted selection if they had one. Release claims on a successful switch or pre-game departure. Clear readiness on a successful switch. Recheck uniqueness and readiness at Start so races with edits, disconnects, or host changes cannot start an invalid game.
4. **Commit the roster and enter play.** Use accepted drafts to form the party once, when generating a fresh world. Cap a loaded lobby at the size of the original party and reject draft submissions for any existing world, even when a roster slot is free. Bind each connected player to an existing entity at Start. Keep unclaimed members in the world and handle their turns as away, as the current server does. Mark dead characters in the picker and apply the existing death and resurrection rules. Use the existing snapshot path to send the authoritative world and each player's character ID. Failed start validation leaves the lobby and saved world available to retry.
5. **Persist bindings alongside the world.** Reuse world capture to save character IDs, attributes, skills, equipment, inventory, gold, and location. Capture the roster bindings alongside the world on the server between turns, so both refer to the same state. Update both the in-game and dedicated server save paths. Separate the save format version from the network protocol version, with a reader for the current saves that reconstructs legacy bindings once using the old name convention. The live protocol can then be bumped without hiding or rejecting otherwise compatible saves.
6. **Close the completed game.** Update `ApplicationScreen` and the server's end-of-game transition together. In single player, leave the local session and return to the main menu. In multiplayer, keep the connected players in the lobby, clear the ended world's selections and readiness, and prepare fresh drafts when players choose to start again. Use a **Continue** action on the game-over screen to make the destination clear. The host can start play once the new party has been created.

## Remaining build defaults

1. Allow unused attribute and skill points, with allocation bounded by the point pools, the starting baseline, and existing game limits.
2. Require a nonblank character name. Allow duplicate display names and distinguish roster entries by character ID and associated player when shown in the lobby.
3. Allow repeated base item types in the enchanted stock when drawing from the exact-rarity compatible pool.

## Implementation risks

1. **Control conflicts.** Route each event to the creator, active tab, or text field exactly once. Check that holding a key after opening or leaving a tab does not trigger a second action in the destination screen.
2. **Derived values and refunds.** Leveling handlers change resource maxima, and stack rows can represent several specific items. Verify that refunding and reassigning points produces the same final build regardless of edit order, and that returning a stack refunds the locked prices of the exact items returned.
3. **Party integrity.** Saved characters have references in the turn queue, map, and headstones. Remap controllers by GUID while keeping those entity references intact. Verify that a player switching characters or a former player returning never assigns two controllers to the same entity.
4. **Save compatibility.** Legacy saves can use the same name for the lobby player and the character. Test migrating those saves and verify that an automatic selection is only a convenience for a matching name, with the rest of the saved roster still available to choose.

## Delivery and verification

1. Implement the draft rules and catalog first. Test budget boundaries, exact stock and rarity, cheapest materials, price adjustments, equal prices across characters, full refunds, and independent stock. Verify that two edit sequences with the same final allocations produce the same final build and set resources to their maxima at start.
2. Build the shared creator and connect New Game. Use the headless SadConsole tests to verify mouse and keyboard parity, tab jumps, focus, names containing Q/E, validation errors, and cancellation. Verify that gameplay exit shortcuts cannot fire inside a tab and work in their gameplay screens. Verify that a customized character spawns and survives a save/load round trip with the same ID and state.
3. Add the multiplayer lobby, start requirements, and save compatibility. Exercise simultaneous claims, automatic selection, takeover of an unclaimed character, duplicate-claim rejection, and rejection of new drafts for a saved world. Verify reconnects, unclaimed original party members, and saves written by the dedicated server. Test legacy saves through the real load entry point. Check both game-over destinations and verify that a new multiplayer game starts from fresh drafts.
4. Run the solution test suite. Use the real window for the visual checks in `CLAUDE.md`, including the full-width tab strip, hit targets, name caret, and list/details borders at normal and maximized sizes.
