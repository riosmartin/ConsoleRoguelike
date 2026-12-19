# Plan - Skill unlocks, passive abilities and active abilities

**Status** - Implemented. Section 8 records the approved decisions and initial playable content.

## 1. Goal

Character skills have three kinds of unlocks. A recipe is unlocked through the character's base skill level. An active ability can be used when the character meets its effective skill requirement and its normal execution requirements. A passive ability automatically applies its mutations while the character meets its effective skill requirement, including bonuses from equipment. The effect is removed when the requirement is no longer met.

The existing skill XP system and continuous leveling benefits provide the progression foundation. Each unlock should be visible from the skill screen, with its requirement and current availability. The design supports future content for all 22 skills.

| # | Unlock type | Level used | Behavior when a bonus item is removed |
|---|---|---|---|
| 1 | Recipe | Base skill | Availability stays the same |
| 2 | Passive ability | Effective skill | Automatically removes its mutations if the threshold is crossed downward |
| 3 | Active character ability | Effective skill | Unavailable for new casts below the threshold |

For example, a character has base Swords 18, a ring granting +5 Swords and a passive unlocked at level 20. Equipping the ring activates the passive at effective level 23. Removing the ring returns effective Swords to 18 and removes the passive. A recipe requiring base Swords 20 is unavailable throughout, unless the character already learned it through a recipe item.

## 2. What already exists

1. `BaseCharacter` stores fractional base levels in `_baseSkills` (whole level plus XP progress), and integer bonuses in `_bonusSkills`. `GetSkill` returns the effective level. `AlterBaseSkill` and `AlterBonusSkill` invoke `SkillLevelingHandler` and emit skill-change events. Existing per-level benefits, such as spellpower, maximum mana and vision, already respond to equipment bonuses. These benefits remain the continuous rewards for each level.
2. `SkillExperience` and `AddSkillXp` implement the progression described in [SkillLeveling.md](Completed/SkillLeveling.md). The base level caps at 100, the XP requirement depends on the base level, and regular gameplay awards XP to player characters. Actual combat, spell, crafting, trade, theft and discovery actions use this system. Some described training routes await their underlying gameplay mechanics (section 6).
3. `CharacterAbility` defines `ParentSkill` and `MinimumSkillRequired`. `CharacterAbilities` registers stateless ability definitions by type and skill. `WorldGenerator.CreateWorldProperties` discovers them from content. `HasEnoughSkill` already uses the effective skill total. Four usable spells exist at level 1 (Spark, Mystic Augment, Berrycraft, Rotting Feast). Apocalypse at Red Magic 100 currently has its requirement declared but no active casting implementation.
4. `ActiveAbility` already supplies costs, cooldown metadata and turn consumption. Three targeting interfaces cover self, item and tile targets. `CastSelfTargetAbilityAction`, `CastItemTargetAbilityAction` and `CastTileTargetAbilityAction` validate skill at execution, including after a client selected an ability. The cooldown property exists, but the character casting actions do not currently enforce per-character cooldowns. Item abilities and crafting sources also have execution paths that should retain their existing rules.
5. `Recipe.UnlockedBy` already contains a list of `SkillRequirement` values. `PlayerCharacter.KnowsRecipe` accepts a starter recipe, a recipe learned from an item, or one whose base skill requirements are all met. Existing examples are Short Sword (Swords 5), Long Sword (15), Great Sword (25) and Spark Wand (Red Magic 10). `CraftAction` validates recipe knowledge. The crafting UI already distinguishes known recipes and shows their requirements. The new work is exposing these unlocks in Skills and expanding content where appropriate.
6. `CharacterMutator` already supports reversible effects through `Mutate` and `Unmutate`. Implementations include stat, attribute, maximum resource and bonus skill mutations. `BaseEquipment` applies equipment mutations on equip and removes them on unequip. `BaseCharacter` also has a `Buff` collection, but the existing `Buff` class is an empty foundation and has no duration/effect lifecycle.
7. `SkillsScreen` lists skills and their `CharacterAbility` children, with separate details and action writers. It refreshes on changes to base and bonus levels. Recipe unlocks currently appear in the crafting UI instead. The action key executes only usable active abilities.
8. Captured character state contains base and bonus skills, derived stats, attributes and resource maxima/current amounts. `RestoreState` deliberately restores these directly without applying handlers. This is critical for passive effects and multiplayer replicas.

## 3. Ability and recipe definitions

1. Retain `CharacterAbility` as the shared skill requirement and identity interface. Add `PassiveAbility : CharacterAbility`, with an ordered, immutable list of reversible `CharacterMutator` definitions. Keep each concrete definition stateless, with no character-specific activation flag stored in the shared ability registry.
2. Retain the current active targeting interfaces and their action entry points. Gameplay active abilities implement `CharacterAbility` plus the existing active targeting interface, allowing them to be registered and cast just like existing spells. Use the existing `AbilityIdentity` and localized descriptions for both kinds. Passive details describe lasting effects, and active details describe costs, range, cooldown and effects.
3. Make the distinction between recipe and ability unlocks explicit at their respective call sites. Reuse `Recipe.UnlockedBy` and `PlayerCharacter.KnowsRecipe` for crafting, and `Character.HasEnoughSkill` for character abilities. Keep all current recipe thresholds and existing recipes learned from items (Q1). A recipe requiring several skills continues to require every listed base threshold, unless learned independently.
4. Add a shared query in `CraftingRecipes` to enumerate recipes referencing a specific skill. Its output and `CharacterAbilities.GetAbilitiesForSkill` provide the skill's unlock list. Recipe definitions own their requirements, preserving the existing crafting categorization and quality rules. A recipe with multiple required skills may appear under each relevant skill while remaining a single recipe in crafting.
5. Validate content definitions during normal registry initialization. Check thresholds, duplicate types, correct skill associations, and valid passive mutation definitions. Fix the reversed assignability check in `CharacterAbilities.GetAbility` when using that lookup for the new ability types. Keep item-granted abilities distinct from character skill unlocks where their existing item rules differ.

## 4. Passive activation and character state

### 4.1. Reconciliation

1. Give each character access to the `CharacterAbilities` registry supplied by its world's content. Because `AlterBaseSkill` and `AlterBonusSkill` currently have no `World` argument, attach the registry explicitly during character initialization. Use the existing creation paths, including `StarterCharacters.CreateDraft`, `WorldGenerator`, humanoid and creature blueprints, and summons. Ensure the same registry is bound when restoring a world or creating replica entities. Small test fixtures can use an empty registry.
2. Store the set of currently applied passive ability types on the character. Reconciliation computes the desired passive set using the eligibility calculation below, compares that desired set to the applied set, removes effects from abilities no longer eligible, and applies effects from newly eligible abilities. It uses the same ordered mutation definitions each time. A reconciliation with identical eligibility performs no mutations and emits no activation/deactivation events.
3. Invoke reconciliation after `AlterBaseSkill` and `AlterBonusSkill`, after those methods have committed the new skill values and run their existing leveling benefits. Changes spanning several thresholds activate or deactivate every relevant passive. Fractional XP changes that leave the relevant integer levels unchanged can skip reconciliation. Compare underlying skills as well as effective skills when passive contributions are present. Direct character creation allocations, level loss, item enchantments, equipment condition changes and every other path that calls these methods use the same mechanism.
4. Batch reconciliation for compound changes, particularly `BaseHumanoid.EquipItem`, which can remove multiple equipped items before applying the replacement. For example, replacing a +5 Swords ring with another +5 Swords ring must leave a level-20 passive continuously active. Apply the final eligibility once at the end of the equipment operation. Do not briefly remove and reapply its maximum mana/HP effects or produce misleading notifications. The batching scope also works for operations that change several skills or skill bonuses together. Standalone changes reconcile immediately.
5. Passive mutations may adjust stats, attributes, maximum resources and grant positive bonus skill levels using existing reversible mutators (Q2). Skill grants contribute to effective skills and their normal per-level benefits, can unlock further passives or active abilities, and leave base skill XP and base-skill recipe eligibility unchanged. Use the existing BonusSkillMutator for fixed skill grants.

   Calculate eligibility from base skills and all non-passive bonuses. Subtract contributions of the currently applied passive set from stored bonuses to obtain those starting values. Starting with an empty desired set, repeatedly add eligible definitions and their positive skill grants to the projected totals, until a pass adds nothing. Use the same effective-level rounding as GetSkill. Each passive can be added at most once, so the calculation terminates even when grants form a cycle. The result is independent of evaluation order.

   For example, a Swords passive unlocked at 20 grants +5 Evasion, and an Evasion passive unlocked at 15 grants +3 Swords. A character with base Swords 18 and Evasion 10 equips an item granting +2 Swords, activating both. Removing the item removes their external support, and recalculation deactivates both, returning the skills to 18 and 10. A passive can grant its own parent skill under the same rule.

   Compute the entire desired set before mutation. Suppress recursive reconciliation while applying the difference, aggregate net passive bonus changes per skill, and run the existing leveling handlers for those changes. Commit final derived values before publishing events. Apply the net maximum resource change before clamping current resources when multiple mutations affect the same maximum in a batch. The supported passive effects are fixed reversible contributions, including positive bonus skills.

6. Existing maximum resource mutations cap the current resource when its maximum decreases and do not refill the newly available capacity when its maximum increases. Preserve that behavior for passives (Q3). This prevents an equip/unequip cycle from restoring HP or mana for free. Batch reconciliation so intermediate passive changes do not unnecessarily clamp a resource when final passive eligibility is unchanged.
7. Apply fixed effects per threshold in the first version. Multiple distinct unlocked passives may be active at the same time and their reversible contributions add together (Q4). Each contribution must be reversed exactly when its passive deactivates.
8. Support every character type that can meet thresholds, including NPCs, using the same rules. Ordinary XP remains player-only. Character-specific state belongs to the character, and registries remain shared immutable definitions. Activation should affect only the relevant character. Death, resurrection and map changes preserve the character's state and normal equipment behavior without adding duplicate effects.

### 4.2. Saving and networking

1. Capture the applied passive types with the character's existing state, ordered by stable type name. The already captured attributes, stats and resources include the mutations. During restoration of a new-format save or replica, restore the set alongside those values without invoking `Mutate` again. Bind definitions from `WorldProperties` without replaying already applied effects.
2. Newly created characters start with an empty applied set and reconcile after their initial attributes, skill allocations and equipment are established. Support the new save format and corresponding multiplayer snapshots (Q5). Capture passive contributions through the applied set and stored total bonuses so subsequent reconciliation can reconstruct non-passive bonuses.
3. Emit localized passive activated/deactivated events for relevant changes, along with the normal stat/resource events emitted by the mutators. Replicas receive the state and present the events. They do not independently mutate character stats in response to them. Distinct character and ability identities allow clients to report which passive changed. Preserve deterministic ordering to avoid differences in state hashes.
4. Validate cast and craft eligibility again on the server after other players' actions or an equipment change. Stale selections in ordinary multiplayer gameplay may no longer be eligible. Rejected actions consume neither resources nor turns and grant no XP under the existing validation rules.

## 5. Active abilities and presentation

1. Existing character casts should use the current effective skill level for authorization and scaling. A temporary skill bonus allows a cast while equipped. Losing the requirement disables new casts. Any effect that was already resolved remains part of the game state. Timed effects already cast persist for their full duration independently of later skill changes (Q6).
2. Implement cooldown handling for character abilities (Q7). Keep a per-character last-use or ready-at-round value per ability type. With the existing time system, one minute is five completed rounds. Store the ready round (World.CurrentRound at cast plus the ability cooldown) and use the existing `Cooldown` value in rounds, with eligibility checked at execution and the cooldown starting only upon a valid performed cast. A cooldown remains even if the ability becomes unavailable because of unequipping and returns later. Rest advances world rounds and therefore cooldowns. Persist cooldowns through save/load and multiplayer. Use existing spell declarations for initial testing: Spark 0, Berrycraft 5, Rotting Feast 5 and Mystic Augment 60 rounds. Display remaining rounds. Check any skill-based crafting-source casting routes for consistent cooldown eligibility and consumption. Item and wand cooldowns retain their independent behavior.
3. Give non-magic active abilities a clear restriction appropriate to the skill, such as equipped weapon type, wielding two weapons or wearing the required armor. Use existing equipment and targeting queries. A technique should preserve weapon durability, ammunition, attack outcomes, loot, XP and attack presentation by reusing the normal combat procedures. Do not directly call damage alteration from a new attack technique if the existing attack resolution should apply.
4. Ordinary physical techniques consume the character's turn and use a cooldown (Q8). More powerful magic abilities continue using their respective mana. A passive consumes neither turns nor resources to remain active. Avoid repeated free active effects that can be exploited in turn-based time.
5. Preserve the active skill screen layout and skill list. Replace its child type (`SkillWithAbilities`) with a presentation model such as `SkillUnlock` that can show character abilities and recipe references without treating recipes as castable abilities. Group or mark each child as Active, Passive or Recipe, sort by its threshold, and keep locked entries visible to motivate progression. The selected skill shows base level, bonus, effective level, XP progress.
6. For an active entry, show required/effective skill, costs, target, cooldown and availability. For a passive entry, show the required effective level, current active status and precisely what changes (e.g. +2 vision). For a recipe, show the base requirements and whether it is available through skill or prior learning. The action key only casts an active ability. For recipes, show ingredients and source requirements using existing recipe presentation where possible (Q9).
7. Update the skill screen when equipment, skills, learned recipes, resources and cooldown readiness change. Keep the selected item/ability stable when refreshing, and ensure cast commands cannot continue from an invalid stale selection. Use the existing recipe-unlock log path in `RootScreen.UpdateKnownRecipes`, the existing base skill level-up events and new passive change events. Recommend one concise unlock notification at a level-up or an actual passive activation/deactivation, with repeated equipment swaps avoiding redundant messages.
8. Follow `docs/Localization/Guide.md` and the glossary. Add all display strings in English and Spanish, with ability identities, description descriptors and resource/skill formatting using the existing conventions. Keep the gameplay definitions and presentation text separate.

## 6. Review of all existing skills and possible unlocks

The table records current training and possible content, not approved balance values. The passive and active ideas are examples of what the new architecture can support. Start with effects using existing statistics or action systems. More specialized mechanics should have their own design when selected. Weapon-specific effects must actually check the relevant weapon category, since global `MeleeHit`/`RangedHit` mutations affect other weapon types as well.

| # | Skill | Current training | Example passive | Example active / recipe direction |
|---|---|---|---|---|
| 1 | Red Magic | Spark, wand casts, red crafting and Spark as fire source | Increased Red Mana capacity | Ignite target or elemental burst; existing Spark Wand recipe |
| 2 | Blue Magic | Mystic Augment | Increased magical resistance | Protective ward or mana disruption; blue potion/wand recipes |
| 3 | Green Magic | Berrycraft | Increased poison resistance | Healing or restorative spell; food and green potion recipes |
| 4 | Black Magic | Rotting Feast | Increased disease resistance | Corrupting strike or life drain; black potion recipes |
| 5 | Swords | Sword strikes and crafting | Sword-specific accuracy or crit | Precise slash; existing sword tiers |
| 6 | Axes | Axe strikes | Axe-specific damage or crit | Heavy cleave; axe recipes |
| 7 | Daggers | Dagger strikes | Dagger-specific accuracy | Piercing stab; dagger recipes |
| 8 | Blunt Weapons | Blunt/staff attacks | Blunt-specific damage | Crushing strike; mace/hammer recipes |
| 9 | Bows | Bow shots | Bow-specific accuracy | Aimed shot; bow/arrow recipes |
| 10 | Crossbows | Crossbow shots | Crossbow-specific crit | Piercing bolt; crossbow/bolt recipes |
| 11 | Unarmed Combat | Bare-handed strikes | Unarmed-specific hit or crit | Focused punch; optional wraps/hand equipment |
| 12 | Dual Weapons | Resolved dual-wield strikes | Reduced dual-wield penalty | Paired strike; paired weapon techniques |
| 13 | Throwing | Pending playable throw action | Throwing power/precision | Accurate throw; throwing-item recipes |
| 14 | Shields | Pending shield/block mechanics | Improved shield block | Shield bash or guard stance; shield recipes |
| 15 | Light Armor | Receiving/avoiding attacks while wearing it | Evasion or an armor-specific resistance bonus | Evasive step; light armor recipes |
| 16 | Heavy Armor | Receiving/avoiding attacks while wearing it | Physical resistance while equipped | Brace or defensive stance; heavy armor recipes |
| 17 | Evasion | Dodges and being hit after dodge opportunity | Increased dodge | Quick retreat; traps-related effects when available |
| 18 | Sneaking | Indirectly through theft | Increased stealth | Move silently or sneak attack once supported |
| 19 | Legerdemain | Theft | Increased stealing | Distract or pickpocket technique; lock/trap tools when supported |
| 20 | Perception | First sighting of characters | Increased vision range (particularly meaningful with night lighting) | Survey or reveal hidden features once supported |
| 21 | Persuasion | Purchases and sales | Improved bartering | Negotiate or recruit when dialogue supports it |
| 22 | Crafting | Crafting recipes | Increased crafting power | Masterwork craft or specialized repair when available; recipes that require general Crafting |

1. Existing magic skills already supply one active ability at level 1. Retain these entry-level spells and existing recipe requirements (5/15/25 for swords and 10 for Spark Wand). Each ability and recipe defines its own independent threshold (Q10), including different thresholds or several unlocks at the same level within a skill.
2. The initial passive content can focus on effects the game already uses, such as mana capacity, vision, bartering, crafting power, dodge, resistance and stealing. Weapon-specific or armor-specific effects should use explicit scoped modifier calculations in combat or equipment queries. A passive that improves Swords should not unintentionally improve an equipped axe through a global mutation unless that general benefit is intentional.
3. Throwing and Shields lack their own complete playable training loops. Some armor repair, stealth, traps, lockpicking, recruitment and item repair/deconstruction activities are also deferred in the completed SkillLeveling plan. A bonus item may still unlock a passive whose required skill is met. Defer missing gameplay and training mechanics to separate features (Q11).
4. Implement a representative selection of passive, active and recipe unlocks first, using the initial content in section 8. Design the complete ability catalog and balance values separately. The table is an initial content direction for each skill, including ones without current spells or complete mechanics.

## 7. Implementation and verification

1. Audit existing skill-level handlers against the current stats and combat/crafting consumers. Several localized training/benefit descriptions describe intended future mechanics. Preserve implemented progression and update any affected descriptions to match the actual rules as new content is introduced. Confirm the current action-based XP routes with existing tests.
2. Implement the passive ability interface, registry binding, reversible reconciliation and equipment batching. First use tests with multiple simple passive thresholds and representative effects. Cover base level gain/loss, a bonus item temporarily crossing a threshold, overlapping items, replacement with an equivalent bonus, compound multi-skill modifiers, no-op changes, multiple distinct passives, and repeated equip/unequip cycles. Cover passive skill grants unlocking further passive and active abilities, cascading removal, self-grants, mutual dependencies with and without external support, overlapping sources and independent base-skill recipe requirements. Verify actual stat and resource values, including HP/mana clamping and no free healing.
3. Extend capture/restore and character creation paths. Cover fresh characters, draft edits and resets, NPC blueprints, new creatures, death/resurrection, save/load with an active passive, and clients applying the same server updates without duplicate mutations. Verify map transitions, rest and reconnect preserve the right passive set.
4. Expose recipe requirements in the skills list without changing the existing base-skill unlock calculation. Test base versus bonus levels, multiple requirements, starter and learned recipes, lost base skill, existing recipe selection refresh and execution validation. Ensure a learned recipe is still craftable where the current learning rules allow it.
5. Implement character-active cooldown and non-magic technique policy. Verify effective-level eligibility, costs, target/equipment checks, invalid selections, simultaneous ordinary multiplayer actions, cooldown persistence and advancement during both time modes and inn rest, per-character and per-ability independence, exact expiry boundaries, zero cooldowns, cooldown retention through equipment swaps and temporary loss of eligibility, and crafting-source usage where applicable. Reuse existing ability/attack/action XP awards, checking that new techniques award XP once per resolved action as appropriate.
6. Implement the unified skill screen unlock presentation. Test active/passive/recipe entries, locked and unlocked states, localized descriptions and thresholds, selection preservation, cast commands and recipe details. Verify layout and readability with the real game renderer according to CLAUDE.md.
7. Add the agreed initial ability and recipe content, with gameplay tests for each implemented effect. Run the full test suite using `dotnet test src/ConsoleRoguelike.sln`. Use the existing three-player integration setup for one host and two TCP guests to exercise temporary unlocks, equipment replacement, skill gain, recipe availability, ability use and state agreement. Update `docs/Architecture.md` when implementation is complete.

## 8. Approved decisions and initial content

1. **Q1 - Recipe learning.** A recipe learned from an item is available even below its base skill requirement. Skill-based unlocking requires all listed base thresholds.
2. **Q2 - Passive mutations.** Passive abilities can grant effective skill bonuses in addition to other reversible mutations, with chained eligibility as described in section 4.1.
3. **Q3 - Resource maximums.** Increasing a maximum leaves the current amount unchanged. Decreasing it clamps the current amount to the new maximum.
4. **Q4 - Stacking.** All eligible distinct passives activate simultaneously and stack their contributions.
5. **Q5 - Saves.** Existing saves from before this feature need no migration. New saves and multiplayer replicas preserve applied effects and cooldowns.
6. **Q6 - Active unlocks.** Every character active uses effective skill. Already cast effects persist for their full duration after the requirement is lost.
7. **Q7 - Cooldowns.** Implement per-character, per-ability cooldowns in world rounds. Use the existing nonzero spell cooldown declarations for initial testing, alongside zero-cooldown Spark.
8. **Q8 - Non-magic actives.** Physical techniques consume a turn and use cooldowns with appropriate equipment and target requirements.
9. **Q9 - Skills UI.** Show every defined unlock, including locked entries, from the beginning.
10. **Q10 - Thresholds.** Every ability and recipe has its own skill requirement.
11. **Q11 - Missing gameplay.** Retain current action-based training. Defer the remaining training actions and underlying gameplay mechanics.

### Initial implementation content

The following starting values provide a small playable set for verification and later balance review.

1. Retain the four usable magic spells and their declared requirements, costs and cooldowns.
2. Retain the existing Short Sword, Long Sword, Great Sword and Spark Wand recipes and their requirements.
3. Add a Red Magic passive at level 10 granting +5 maximum Red Mana, and another at level 15 granting +2 effective Blue Magic. These exercise different thresholds, reversible resource capacity and passive-granted access to the existing Blue Magic spell.
4. Add a Blue Magic passive at level 2 granting +2 maximum Blue Mana. This exercises chained passive activation alongside normal per-level benefits.
5. Add a Swords active technique at level 12 with a 5-round cooldown, consuming a turn and requiring an equipped sword and valid melee target. Reuse normal melee attack resolution with a modest accuracy bonus for this technique, preserving durability, XP and combat events.
6. Test fixtures exercise dependency cycles, overlapping bonuses and simultaneous passives independently of playable content.

These are provisional content and balance values. The architecture supports changing them independently. The complete skill ability catalog can be designed later.

## 9. Future scope

1. Mastery abilities or achievements for reaching maximum base skill level are reserved for a later feature.


## 10. Implementation verification

1. Automated regression coverage exercises chained passive activation and loss, resource maxima, effective-skill versus base-skill availability, sword techniques, cooldown rejections and save restoration.
2. Three-player TCP integration tests exercise equipment replacements, passive events, independent cooldowns, cast rejection, expiry and inn rest while comparing each replica with the server.
3. The actual game renderer was exercised through the hidden-window harness to verify skill lists in character creation and the active, passive and recipe details during gameplay.
4. Multiplayer protocol version 8 identifies the new character state format.
5. The final full solution test run passed all 5,441 tests.
