# Plan – Skill leveling

**Status** – Implemented and tested. All 13 decisions are recorded in §6. Deferred training activities remain listed in §3. The solution builds, and the 2,847 selected headless tests across GameRules, Demo, Application, Multiplayer and Server passed on 2026-12-18.

## 1. Goal and starting architecture

Characters gain experience (XP) in individual skills through the activities described in their identities. A successful direct use earns more XP than an indirect use, and a performed but failed attempt earns one quarter of its corresponding successful XP. Each successive base skill level costs more XP, up to level 100.

The existing systems already provide much of the foundation.

1. `BaseCharacter._baseSkills` stores a `ResourceF` per skill, capped at 100. Its integer part is the base level and its fractional part is progress toward the next level. Equipment bonuses are stored separately, and `GetSkill` returns the effective level used by gameplay.
2. `AlterBaseSkill` already invokes the appropriate `SkillLevelingHandler` when crossing an integer level and emits `CharacterBaseSkillLevelChangedEvent` and `CharacterSkillChangedEvent`. This applies the existing skill benefits, such as increased spellpower and maximum mana, and makes new recipe and ability thresholds reachable during play.
3. Before implementation, `CharacterSkillXpChangedEvent` existed without a gameplay producer. The skill details screen already showed the fractional part of the base skill as a percentage.
4. `CaptureState` and `RestoreState` already persist base skills and their derived stats. Multiplayer uses these captured values to synchronize the authoritative server state to clients, including in single player.
5. The training descriptions for all 22 skills are in `Application/Files/Localization/en/skills.ftl` and its Spanish counterpart, referenced by `Application/Files/Identities/Skills.json`. The coverage table in §3 follows those descriptions.

## 2. Experience and progression

### 2.1. XP required for a level

Use a single increasing curve for all skills, with a small quadratic component so that the gap between levels grows as the character advances (Q1).

```text
L = current whole base skill level (0–99)
XP required for L → L + 1 = 80 + 4 × L + floor(L² / 20)
```

| # | Current level | XP for next level | Successful direct uses at 16 XP each (from 0% progress) |
|---|---:|---:|---:|
| 1 | 0 | 80 | 5 |
| 2 | 10 | 125 | 8 |
| 3 | 25 | 211 | 14 |
| 4 | 50 | 405 | 26 |
| 5 | 75 | 661 | 42 |
| 6 | 99 | 966 | 61 |
| 7 | 100 | Mastered | — |

From level 0 to 100, this totals 44,185 XP, or 2,762 successful direct uses at 16 XP each if all unused XP carries forward. Starting skill points from character creation reduce the remaining cost. The constants can be tuned together after seeing how often each skill is used in the game.

### 2.2. XP per action

| # | Type of training | Successful | Failed |
|---|---|---:|---:|
| 1 | Direct use of a skill, such as striking with a sword or casting a spell | 16 | 4 |
| 2 | Indirect or slight training, such as crafting a sword or using Spark as a crafting fire source | 8 | 2 |
| 3 | Armor training per equipped piece of that type (§4.1) | 8 | 2 |
| 4 | Trade and theft (§4.3) | Based on item value | One quarter of the successful award |
| 5 | Action rejected during validation, such as a missing item, target out of range or insufficient mana | 0 | 0 |

Keep these amounts and the success/failure multiplier in the GameRules skill code, so they are easy to balance. The action or outcome determines the skill, the applicable amount and whether the attempt succeeded. A single action may train several relevant skills, each with its own XP amount. For example, crafting a sword gives 16 Crafting XP and 8 Swords XP, while stealing gives value-scaled Legerdemain and Sneaking XP.

Failed attempts in this plan are attempts that were actually executed and resolved. A miss, a dodge by the opponent or a failed theft qualifies. An action that the engine rejected before execution gives zero XP, since a stale selection in multiplayer or an unavailable resource never led to a performed attempt. An `Ignored` attack result, such as the second weapon striking an already-dead target, also gives zero XP.

### 2.3. BaseCharacter API and storage

1. Add `AddSkillXp(CharacterSkill skill, int xp, EventBag eventBag)` to `BaseCharacter` and the `Character` interface. This is the common entry point for training and is available to all character implementations.
2. Place the XP curve and award amounts in the existing `Characters/Skills/` namespace, using a small shared rules class. The curve depends on the whole **base** level. Equipment bonuses have no effect on the cost of improving the base skill.
3. Reuse the fractional `ResourceF` representation. Decode the fractional part to raw XP using the requirement for the current level. Round to the nearest integer and keep the decoded value below the next-level threshold. All thresholds are small enough to recover integer XP reliably from the stored float. This preserves existing fractional progress and avoids introducing a second source of skill state.
4. Add the award, subtract the XP requirement whenever the total reaches it, increment the level and use the new level's requirement for any remaining XP. Once level 100 is reached, consume only the XP needed to reach it and discard the remainder. For example, at level 0 with 75 XP, an award of 16 results in level 1 with 11 of the 84 XP required for level 2.
5. Convert the result into `whole level + remaining XP / next-level requirement` and apply the resulting change via `AlterBaseSkill`. Its existing handlers support a change spanning more than one level and will apply the corresponding benefits once. Avoid floating-point drift by decoding integer XP before accumulation and encoding the final fraction once. At level 100 the stored value is exactly 100 and further awards are no-ops. Zero XP is a no-op and negative XP is invalid for this method.
6. Provide a shared way to read the current XP and next-level requirement for presentation. Reuse `CharacterSkillXpChangedEvent` for successful awards, with `Delta` representing XP accepted and `NewValue` representing the remaining raw XP toward the next level (zero at mastery). The existing base-level event reports the resulting integer level when an award crosses a threshold.
7. Keep ordinary skill allocation in character creation and bonus skill changes on their existing methods. Captured state continues to include the fractional base value, so existing characters and saves require no new XP field. A pre-existing fractional progress value is interpreted using the new curve, subject to rounding to the nearest XP. Perception's discovery history is a separate part of player state (§4.4).
8. Ordinary training rewards are limited to `PlayerCharacter` (Q3). The base XP method remains available for all characters and their derived types.

## 3. Which actions train each skill

Implement the training routes supported by the game today (Q2), including the first-sighting Perception route approved in Q10. The final column records which training activities from the identities are deferred to future features or content.

| # | Skill | Direct training in scope (16/4 XP unless specified) | Indirect training in scope (8/2 XP unless specified) | Training deferred |
|---|---|---|---|---|
| 1 | Red Magic | Casting Red spells (`SparkAbility`), including wand casts | Crafting Red magic items, using Spark as a crafting fire source | Creating Red scrolls |
| 2 | Blue Magic | Casting Blue spells (`MysticAugmentAbility`) | — | Creating Blue scrolls and Blue magic items |
| 3 | Green Magic | Casting Green spells (`BerrycraftAbility`) | — | Creating Green scrolls and Green magic items |
| 4 | Black Magic | Casting Black spells (`RottingFeastAbility`) | — | Creating Black scrolls and Black magic items |
| 5 | Swords | Attempting sword strikes | Crafting swords | Repairing swords |
| 6 | Axes | Attempting axe strikes | — | Crafting and repairing axes |
| 7 | Daggers | Attempting dagger strikes | — | Crafting and repairing daggers |
| 8 | Blunt Weapons | Attempting blunt weapon strikes (includes staves via `CombatSkill`) | — | Crafting and repairing blunt weapons |
| 9 | Bows | Attempting bow shots | — | Crafting and repairing bows |
| 10 | Crossbows | Attempting crossbow shots | — | Crafting and repairing crossbows |
| 11 | Unarmed Combat | Attempting bare-handed strikes | — | — |
| 12 | Dual Weapons | Each resolved strike while using two weapons | — | — |
| 13 | Throwing | — | — | Throwing items (`ThrowItemAction` is incomplete and has no player entry point) |
| 14 | Shields | — | — | Blocking and receiving attacks while equipped with a shield |
| 15 | Light Armor | Receiving or avoiding attacks (8/2 XP per light armor piece) | — | Crafting and repairing light armor |
| 16 | Heavy Armor | Receiving or avoiding attacks (8/2 XP per heavy armor piece) | — | Crafting and repairing heavy armor |
| 17 | Evasion | Dodging a melee/ranged attack or being hit after an opportunity to dodge (4 XP) | — | Avoiding or triggering traps |
| 18 | Sneaking | — | Stealing (value-scaled) | Passing characters undetected and performing sneak attacks |
| 19 | Legerdemain | Stealing (value-scaled) | — | Picking locks, disarming traps and laying traps |
| 20 | Perception | First sighting of another character | — | Identifying characters and detecting stealth, traps and hidden objects through dedicated mechanics |
| 21 | Persuasion | Buying or selling items (value-scaled) | — | Hiring mercenaries |
| 22 | Crafting | Crafting any recipe | — | Repairing and deconstructing items |

The existing item categories allow the crafting implementation to recognize other weapons, armor and colored scrolls once their recipes are introduced. Only swords currently have equipment crafting recipes, and `BlankScroll` is the only concrete scroll. Throwing and Shields will have no trainable actions in this release. Gathering is reserved for a future Gathering skill (Q9).

## 4. Integration strategy

### 4.1. Combat

1. Attach optional training skill information to the generated `Attack` so that each actual strike knows its origin. `MeleeWeapon.CombatSkill` and `RangedWeapon.CombatSkill` already provide the correct skill. `BaseHumanoid.GetUnarmedAttack` supplies `UnarmedCombat`, and dual-wielding strikes carry `DualWeapons` in addition to their own weapon skill. A weapon in each hand qualifies, including a one-handed ranged weapon paired with a melee weapon. The same metadata can support future sneak attacks.
2. Award attacker XP from `MeleeAttackAction` and `RangedAttackAction` after resolving the individual strike and its on-hit effects. Use `AttackResultType.Hit` for full XP, `Missed`, `Dodged`, `Blocked` or `Negated` for a quarter, and `Ignored` for zero. Critical hits and kills count as ordinary successes. The resolved attack uses the original hit chance and damage even when training advances a skill. Any other living character is an eligible target, including friendly characters and allied players. Self-inflicted attacks, attackable scenery and ignored attacks give zero combat/defense XP (Q4). Dual wielding awards both the weapon skill and Dual Weapons for each non-ignored strike (Q5).
3. Award defensive XP from the actual `BaseCharacter.ReceiveAttack` outcome after damage is calculated and before death handling, including lethal blows. For Evasion, a successful dodge earns 16 XP. An accuracy roll that passed but resulted in a hit earns 4 XP, including at zero Dodge to allow training to begin. An attack that missed its accuracy roll gives zero Evasion XP. Count the equipped armor pieces of each type separately. The current five armor slots are Head, Chest, Legs, Feet and Hands. A physical hit (including zero damage after resistance) earns 8 XP per equipped piece of that type. A dodge or an accuracy miss earns 2 XP per piece (Q13). Attacks that do not interact with armor or roll dodge grant zero XP to the respective defensive skills. Only actual equipped items categorized as `ArmorLight` or `ArmorHeavy` contribute to their type's count.
4. Throwing and shield training are deferred as recorded in §3. Their resolved action or attack outcomes can use the same XP method when the corresponding features become playable.
5. Leave attack predictions, tooltips and UI previews free of state changes. The same `Attack` can be produced there, but XP is awarded only when the authoritative action actually performs a strike.

The armor awards scale with the number of pieces (Q6). A full set consists of five pieces, so a hit awards 40 XP to that armor skill. Mixed equipment distributes the awards between Light Armor and Heavy Armor.

| # | Light pieces | Heavy pieces | Light XP on hit | Heavy XP on hit | Light XP on miss or dodge | Heavy XP on miss or dodge |
|---|---:|---:|---:|---:|---:|---:|
| 1 | 5 | 0 | 40 | 0 | 10 | 0 |
| 2 | 0 | 5 | 0 | 40 | 0 | 10 |
| 3 | 3 | 2 | 24 | 16 | 6 | 4 |
| 4 | 1 | 0 | 8 | 0 | 2 | 0 |
| 5 | 0 | 0 | 0 | 0 | 0 | 0 |

### 4.2. Magic

1. Make use of `CharacterAbility.ParentSkill` to assign spell XP. Award it once per resolved cast across all three current targeting paths (tile, self and item). Current abilities have `void Cast` methods, so use the concrete cast's resolved outcome and the shared award amounts. This also lets future spells distinguish successful and failed effects, including spells with multiple targets.
2. `BaseMagicWand.Use` calls `Ability.Cast` directly. Awarding direct XP at the resolved cast also handles wand use and avoids a second award from the cast action or item-use action (Q8).
3. `SparkAbility.OnUsedForCrafting` is a separate path that consumes Red Mana to provide fire. Award 8 indirect Red Magic XP when Spark actually provides fire. When a magic recipe itself trains a school, combine any contributions so the caster receives one award for that school per craft.
4. A successfully resolved spell that kills, damages, creates an item, improves quality or consumes an ingredient to produce its effect earns 16 XP. An executed cast that fails to affect its intended target and expends resources earns 4 XP. Rejected casts and ignored targets earn zero. Magical upgrades such as Mystic Augment grant the relevant magic school's XP.
5. The current spells require at least level 1 and mana. Wand casts provide an item-based entry into Red Magic. Starting points and existing usable magical items determine which schools can be trained immediately at level 0. Further novice-training mechanics and usable spell scrolls belong to future features (Q2, Q8).

### 4.3. Crafting, theft and commerce

1. `CraftAction.Perform` already has the actual products, consumed ingredients and source providers. Award 16 Crafting XP once per executed recipe after the product quality and ingredients have been resolved. Use the products' `CombatSkill` or armor/scroll item categories for correctly related indirect training, once per distinct skill per recipe. `Recipe.QualitySkill` is already set on sword recipes and `SparkWandRecipe`. Magical recipes can use it for indirect magic XP (Q8). Recipe unlock requirements alone describe access to a recipe and may include unrelated skills.
2. `StealItemsAction.Perform` already distinguishes failed and successful theft. Obtain the total value of the selected items at execution and award Legerdemain and Sneaking on both branches, once per theft attempt. Use the outcome that already drives the theft event and hostility, with no extra random roll. A failed theft uses the value of the attempted items and earns one quarter of the successful award for each skill.
3. Award Persuasion after completed `BuyItemsAction` and `SellItemsAction` transfers. Give XP to the player initiating the nonempty transaction. Calculate the value of all items in the transaction before the transfer. Resolve batch quantities and the current transaction's price first so any level-up affects subsequent transactions. Use the same value-based rule for buying, selling and stealing (Q7, Q12).
4. Gathering will train its own future Gathering skill (Q9). Repair and deconstruction training are deferred as recorded in §3.

#### Value-to-XP conversion (Q12)

Use the sum of current `Item.Value` across the involved items, which already accounts for their condition, quality and material. This gives the same training value for an item whether it was bought, sold or selected for theft. The actual transaction price varies with Bartering and the buy/sell multipliers.

```text
V = total current item value in gold
U = max(1, ceil(V / 50)) for a nonempty executed action
Direct XP = 8 × U (Persuasion or Legerdemain)
Indirect XP = 4 × U (Sneaking from theft)
Failed theft XP = successful award / 4
```

| # | Total item value | Persuasion on trade | Legerdemain on theft success/failure | Sneaking on theft success/failure |
|---|---:|---:|---:|---:|
| 1 | 10 | 8 | 8/2 | 4/1 |
| 2 | 100 | 16 | 16/4 | 8/2 |
| 3 | 250 | 40 | 40/10 | 20/5 |
| 4 | 500 | 80 | 80/20 | 40/10 |

This makes a 100-gold transaction equivalent to the ordinary award for direct training, with the indirect award at half the direct amount. Awards stay integer-valued and failed attempts earn exactly one quarter. The minimum unit and rounding mean that splitting small transactions can result in more XP, as accepted in Q12.

### 4.4. Perception through first sighting

1. Award 16 Perception XP the first time a living player sees each other character through its own field of view (Q10). `World.GetVisibleCharacters` already obtains the individual visible characters. The party's shared visibility is used for presentation. Each character, including a friendly NPC, creature or fellow player, can contribute once per observing player. An observer can receive XP for several newly seen characters in the same update.
2. Maintain a set of discovered character IDs on `PlayerCharacter`, and capture it in a deterministic order with the rest of its state. Use IDs so the history survives the discovered character's removal and map transitions. When restoring an older save without this record, start with an empty discovery history. The eligible characters visible when play resumes can then be discovered once. Resurrection and reconnection preserve the saved history.
3. Evaluate discoveries in the authoritative simulation, when play begins and after executed actions or other game changes that affect visible characters. `TurnProcessor` is shared by turn-based and continuous time and is an appropriate integration point for executed actions. NPC movement can bring a new character into view even when the player's position and the visible tiles have stayed the same. Account for map changes, changes in vision range and deaths or resurrections. Process discoveries against a snapshot of the player's visible characters, then update visibility using the resulting skill level. A future simulation step can discover any additional characters revealed by a level-up.
4. Keep `World.GetVisibleCharacters`, `CanSee` and `UpdateVisibility` as queries or visibility operations, since they also run in validation, during state restoration or on multiplayer replicas. Actual new discoveries should be recorded with the simulation's `EventBag` before state updates are captured. Repeated sight of an already discovered character gives zero XP.
5. Dedicated identification, stealth and trap detection mechanics remain future work as recorded in §3.

## 5. Presentation, implementation phases and verification

1. Implement the curve, XP API and state handling first. Verify exact-level thresholds, overflow across different level costs, independent skill progress, equipment bonuses, 100 cap, legacy fractional values, derived stats and level events. Existing character creation and direct `AlterBaseSkill` tests must continue to pass.
2. Integrate melee/ranged attacks and defensive awards. Exercise weapon types, unarmed attacks, dual wielding, eligible targets, each number of armor pieces, mixed armor, hit, miss, dodge, zero damage, lethal and ignored results. Confirm ordinary gameplay XP is awarded to players, including when an NPC attacks a player. Test actual executed actions using deterministic 0%/100% outcomes where the existing rules permit them.
3. Integrate spell, wand, crafting, theft and trade awards. Verify full/reduced awards, the item-value calculation with different quantities and values, and that invalid actions, inspections and previews leave XP unchanged. Confirm that spells and crafted products use their pre-award stats, and that skill-gated recipes and abilities become available with earned levels.
4. Implement first-sighting Perception XP and captured discovery history. Verify initial sight, NPCs moving into view, individual player visibility, repeated sight, map transitions, changes in range, save/load and the older-save default.
5. Add a localized hero level-up log message through a presenter for `CharacterBaseSkillLevelChangedEvent` (Q11). `SkillDetailsWriter` should present the actual percentage from the XP calculation with the existing localized label, and show mastery at level 100. Keep level bonuses distinguishable using the existing skill presentation conventions. Refresh the open skills screen when the hero's skills change, including defensive and discovery XP earned as others act in continuous time, preserving the selection. Any new text belongs in every language's localization file following `docs/Localization/Guide.md` and the Spanish glossary. Update training descriptions to include the approved additions, including magic item crafting, spell crafting sources and first sightings. The percentage and mastery indication provide normal XP feedback, with the log reserved for full level-ups.
6. Exercise the captured state and multiplayer update path with XP earned on the server, save/load and reconnect. Existing snapshots already transport the fractional base skill and modified stats, including skill level-up events. They will also include the discovery history. Clients should display the resulting server values. Confirm that stale actions rejected by the engine grant zero action XP, and that a disconnected/reconnected character resumes its exact progress without repeating discoveries. Cover both turn-based and continuous time since both execute the same action rules.
7. Update `docs/Architecture.md` and the testing documentation as applicable once implemented. Run the relevant automated tests according to `CLAUDE.md` and `docs/Testing.md`, with targeted filters for changed systems. Use a hidden-window game run if actual runtime verification is necessary and a visible window if the chosen UI change needs visual verification. Tune the XP curve and awards through gameplay feedback, particularly for skills with scarce opportunities to train.

## 6. Questions and decisions

All of the user's answers to Q1–Q13 are recorded here and incorporated throughout the plan.

| # | Topic | Decision |
|---|---|---|
| Q1 | Progression pace and awards | The curve in §2.1 applies to all skills. Ordinary direct XP is 16 for success and 4 for failure. Indirect XP is 8/2. |
| Q2 | Scope | Implement the existing playable training actions. Defer the missing features and training routes listed in §3. |
| Q3 | NPC training | Ordinary gameplay XP goes to player characters. The XP method belongs to `BaseCharacter`. |
| Q4 | Combat targets | Any other living character, including allies and friendly characters, qualifies. Self-inflicted attacks, scenery and ignored attacks award zero combat/defense XP. |
| Q5 | Dual wielding | Award the applicable weapon skill and Dual Weapons for each resolved strike. An already-dead target's ignored result awards zero XP. |
| Q6 | Armor and defenses | Count each equipped armor piece by type. Five pieces of one armor type earn a total of 40 XP on a hit. The resulting rate is 8 XP per piece on a hit and 2 XP per piece on a miss or dodge (Q13). Mixed armor earns XP in both skills proportional to the counts. Other defensive behavior follows §4.1. |
| Q7 | Theft and trade | Scale Persuasion, Legerdemain and indirect Sneaking XP with the value of the involved items, using the conversion rate in §4.3 and Q12. |
| Q8 | Magic training | Wand casts grant direct XP. Magic item and scroll crafting and the use of Spark as a crafting source grant indirect magic XP. A cast that uses resources and fails to affect its target earns quarter XP. Existing starting skill allocation and item-based routes are used, with additional level-zero training opportunities deferred alongside their mechanics. |
| Q9 | Gathering | Gathering will have a dedicated skill in the future. It awards no Crafting XP. Magic upgrades train the applicable magic school. |
| Q10 | Perception | Train Perception when a character is seen for the first time. Record discoveries per observing player to preserve progress across repeated sightings and sessions. §4.4 details the integration. |
| Q11 | Player feedback | Show the existing XP percentage and a localized mastery indication. Emit a localized log message for each base skill level-up of the controlled hero. |
| Q12 | Value-based XP rate | Use current `Item.Value` summed across the involved items, in units of 50 gold rounded up. Each unit awards 8 direct XP and, for theft, 4 indirect Sneaking XP. A 100-gold action awards 16 direct XP and 8 indirect XP. The minimum and rounding mean several small transactions may award more XP than one large transaction of equal combined value. |
| Q13 | Armor XP on accuracy misses | Grant 2 XP per equipped piece on a miss or dodge. A full set earns 10 XP on either outcome. Evasion only gets XP if the dodge stage of the attack was reached. |

