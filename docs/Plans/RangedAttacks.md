# Plan - Ranged attacks

**Status:** updated draft for review. Implementation progress is tracked in the checklist in section 9.

Implement player and NPC attacks with equipped bows and crossbows, consuming one compatible ammunition item for each shot. A failed ammunition check returns `NotEnoughAmmoResult`, following the existing action-result naming convention. Balance ranged weapon damage against melee weapons of the same hand usage, targeting approximately 30% more damage for two-handed melee weapons than for two-handed bows. Show the predicted hit chance, critical chance and damage for the current attack target in the right-hand panel. Rickard sells ammunition in Lindernix.

Paths to projects below are relative to `src/`. See [Architecture.md](../Architecture.md) for the action, combat, inventory and state systems.

## 1. Existing implementation and missing pieces

| # | Existing code | What needs implementing |
|---|---|---|
| 1 | GameRules `Combat/RangedWeapon.cs` and Demo `Items/Weapons/BaseRangedWeapon.cs` | A weapon already has damage, range, combat skill, hit/crit formulas and on-hit effects. `GetHitChance(attacker, distance)` throws `NotImplementedException`. `GetRangedAttack` currently calls the distance-independent overload. Add ammunition compatibility and pass the actual shot distance into the attack formula. |
| 2 | Demo `BaseBow`, `BaseCrossbow` and their ten concrete weapons | Five bows and five crossbows exist. All occupy the main hand, all bows and four crossbows are two-handed, and `HandCrossbow` is one-handed. Associate arrows or bolts at the family level and tune the base damage values. |
| 3 | GameRules `Characters/BaseHumanoid.cs` | `GetRangedAttacks` currently checks both hands and has no ammunition or distance information. Change it to construct a single main-hand attack. The equipment and inventory APIs already provide access to the weapons and individual items. |
| 4 | GameRules `Characters/BaseCharacter.cs` and `Combat/AttackResult.cs` | `ReceiveAttack` always deals damage to living characters after resistance reduction. `Attack.HitChance`, `Attack.CritChance` and the defender's `CharacterStat.Dodge` are unused in combat. Implement their resolution and a read-only prediction using the same calculations. |
| 5 | GameRules `Characters/Actions/MeleeAttackAction.cs` | This is the closest example for turn cost, target identity, ordered combat events and applying on-hit effects. There is no corresponding ranged weapon action, ammo check or `NotEnoughAmmoResult`. |
| 6 | Application `Screens/Main/States/AttackState.cs` and `Commands/WalkCommand.cs` | The F attack mode and walking into enemies both submit melee actions. The attack state enforces orthogonal adjacency. Ranged targeting and action submission are missing. |
| 7 | Demo `Characters/AI/AttackBehavior.cs` | Enemies pursue their target and attack in melee when adjacent. NPCs equipped with ranged weapons need a way to select a valid shot. |
| 8 | Demo `Worlds/StarterCharacters.cs`, `Characters/Blueprints/BlacksmithBlueprint.cs` and Application identity files | Weapons can be bought and equipped. Add ammunition and make Rickard its supplier in Lindernix. |
| 9 | Application `MeleeAttackEventPresenter`, `ErrorTexts.cs` and `MeleeItemDetailsWriter.cs` | Ranged-specific combat messages, insufficient-ammo feedback and weapon details are missing. |
| 10 | Application `Screens/Main/InhabitantInfoScreen.cs` | The right panel shows the hovered inhabitant, resources and factions. Extend it to display the predicted outcome while `AttackState` is active. |

## 2. Proposed gameplay decisions

| # | Topic | Proposed behavior |
|---|---|---|
| D1 | Input | F enters the existing attack targeting mode. With an equipped ranged weapon, clicking a valid target submits a ranged attack, including at adjacent range. With melee equipment or no weapon, F uses the current melee targeting rules. Walking into an enemy performs the current melee attack, which can be unarmed when wielding a bow. |
| D2 | Ammunition | Each shot consumes exactly one compatible item from the shooter's inventory, whether it hits, misses, is dodged, crits or is negated. Ammo is permanently spent. |
| D3 | Hands | A ranged action always fires the weapon in `BodyPart.MainHand`. Ranged weapons are main-hand equipment, and each action makes one shot. |
| D4 | Range | Use the weapon's existing `GetRange` and the straight-line `PointExtensions.Distance` used by tile-targeted abilities. A target exactly at maximum range is valid. Require the shooter's own line of sight through `World.CanSee`, including when another party member can see the target. |
| D5 | Turn | A fired shot consumes the turn, with an empty character-resource cost dictionary. An invalid action follows `TurnProcessor`'s existing invalid-action handling. |
| D6 | Hit, dodge and critical chances | Resolve melee and ranged weapon attacks using their attacker's hit/crit stats and combat skill, and the defender's dodge chance. Use the proposed formulas in section 5 for both resolution and the attack preview. |
| D7 | NPCs | An NPC with a valid shot uses it before moving or attacking in melee. Otherwise it follows its existing melee/pursuit behavior. |
| D8 | Targets | Use the existing `CanBeAttacked` and intended-target checks, so characters and attackable objects retain their own `ReceiveAttack` behavior. |
| D9 | Attack preview | While F targeting is active, the right panel shows the effective hit chance after dodge, the probability of a critical hit, and expected damage after resistance and critical-hit weighting for the hovered target. It works for melee and ranged attacks. |
| D10 | Ammunition supplier | Rickard sells arrows and bolts alongside his existing stock. |

The default vision range is 6, while several bows and crossbows have weapon ranges of 7-10. For D4 the effective shooting range is limited by the shooter's visibility too. Vision bonuses can make longer-range weapons more effective.

## 3. Ammunition items and weapon association

### GameRules and Demo

1. Add `ItemCategory.Ammunition` and concrete Demo `Arrow` and `Bolt` items under `Items/Instances/Ammunition/`. Follow the ordinary `BaseItem(Guid id, ItemCondition condition, ItemQuality quality, ...)` constructor pattern. Initial suggested unit weights are 0.02 and 0.04, with base values of 1 and 2 respectively. Ammo condition and quality can use the ordinary item system for value.
2. Add a read-only `Type AmmoType` to `RangedWeapon`. Supply it through `BaseRangedWeapon` or declare it abstract there, with `BaseBow` returning `typeof(Arrow)` and `BaseCrossbow` returning `typeof(Bolt)`. This keeps concrete ammunition definitions in Demo. Use exact item-type matching for the first version, so a bolt cannot be fired by a bow.
3. Use the `Humanoid.GetItems()` and `RemoveItem()` inventory APIs. Each ammunition unit already has its own entity ID. `ItemContainer` stores a list of individual items, while Application's `ItemStack` groups items of the same type for presentation. One shot removes one item instance, even when the inventory displays a stack of 20. Weapon damage continues to come from the weapon formula.
4. Keep ranged equipment restricted to `BodyPart.MainHand`. Update the GameRules `TestRangedWeapon` fixture and ranged weapon test callers for the revised interface and the main-hand-only equipment rule.

### Making ammunition available

1. Retain the proposed character-creation offers for arrows and bolts in `StarterCharacters.StockQuantity`, following the existing individual item and deterministic offer generation. Proposed quantity is 20 of each, allowing players to purchase ammunition alongside their starting weapon. Rickard is the in-world ammunition trader.
2. Add arrow and bolt stock blueprints to `BlacksmithBlueprint` (Rickard), with an initial quantity of 40 each. Extend `Blacksmith.Buys` to accept ammunition alongside the items already accepted by the trader.
3. Add identities to Application `Files/Identities/Items.json` and `ItemCategories.json`. Use an existing appropriate ammunition glyph from the game font (the glyph reference lists an arrow at 282). Add names, descriptions and category names to both `items.ftl` files, including item plurals and Spanish genders. Suggested Spanish terms are *Flecha*, *Virote* and *Munición*, to be added to the glossary.
4. Reusable ammunition crafting or merchant restocking can be designed once ammunition consumption and the desired economy have been playtested. The proposed initial sources provide finite inventories for the first implementation.

## 4. Damage balance

`BaseMeleeWeapon.GetMeleeDamage` and `BaseRangedWeapon.GetRangedDamage` already use the same calculation. They multiply the condition/quality-adjusted base damage by the material multiplier (Wood 0.5, Iron 1.0, Steel 1.5) and truncate to an integer. The best place to balance weapons is their concrete base damage constants, preserving that common calculation and `AlterRangedDamage`.

### Current values

The following are calculated from the current constructors with matching material, condition and quality (Iron, condition 0, quality 0). All weapons have equal weight in the mean.

| # | Group | Count | Base damage values | Mean |
|---|---|---:|---|---:|
| 1 | Two-handed melee, including staves | 9 | 12, 16, 20, 72, 84, 87, 93, 100, 113 | 66.33 |
| 2 | Two-handed bows | 5 | 26, 34, 43, 52, 61 | 43.20 |
| 3 | Two-handed crossbows | 4 | 39, 49, 68, 79 | 58.75 |
| 4 | One-handed melee | 19 | See the dagger, sword, axe and blunt weapon constructors | 31.68 |
| 5 | One-handed crossbow | 1 | 30 | 30.00 |

The requested relationship is `melee = ranged × 1.30`. Ranged damage should therefore be approximately 76.9% of the comparable melee damage. Today the mean of all two-handed melee weapons is about 53.5% greater than the bow mean, and about 12.9% greater than the two-handed crossbow mean.

### Proposed first tuning pass

With the current melee catalog as the baseline, the target mean for two-handed bows is `66.33 / 1.30 ≈ 51.03`. This draft uses the same target for two-handed crossbows and the one-handed melee mean for the hand crossbow (`31.68 / 1.30 ≈ 24.37`). The following values are proportional, rounded adjustments to the current ranged weapon damage progression.

| # | Weapon | Current damage | Proposed damage | Current range |
|---|---|---:|---:|---:|
| 1 | Short Bow | 26 | 31 | 6 |
| 2 | Recurve Bow | 34 | 40 | 7 |
| 3 | Long Bow | 43 | 51 | 8 |
| 4 | Crab Bow | 52 | 61 | 9 |
| 5 | Compound Bow | 61 | 72 | 10 |
| 6 | Hand Crossbow | 30 | 24 | 6 |
| 7 | Light Crossbow | 39 | 34 | 8 |
| 8 | Lever Crossbow | 49 | 43 | 8 |
| 9 | Windlass Crossbow | 68 | 59 | 9 |
| 10 | Arbalest | 79 | 69 | 10 |

The proposed bow mean is 51.00, so average two-handed melee damage is 30.1% higher. The crossbow mean is 51.25, so average two-handed melee damage is 29.4% higher. Average one-handed melee damage is 32.0% higher than the proposed hand crossbow damage.

**Balance decision to review:** this is a catalog-average comparison, including the three low-damage staves. The current bows already deal relatively little damage, so reaching the requested 1.30 ratio requires raising their mean. The weapon prices and progression are quite different across families (for example, the Compound Bow's base price is 96 and the Great Sword's is 142). Review the proposed values against equipment of comparable price and progression, and adjust the pairing or values if tier-specific balance is more important. The ratio in this plan refers to ordinary successful hits before resistance, with equal material, condition and quality. Expected damage per turn will also depend on accuracy, crits and the opportunity to attack from farther away.

## 5. Attack construction, resolution and prediction

1. Complete `BaseRangedWeapon.GetHitChance(Humanoid attacker, int distance)` and adjust `BaseMeleeWeapon.GetHitChance`. The current weapon hit formulas start at zero before stats and skill, so activating hit rolls directly would leave a new character with no chance to hit. Proposed initial formulas, expressed in percentage points, are:

   ```text
   ranged hit = clamp(75 + RangedHit + CombatSkill - 5 × max(0, distance - 1), 5, 100)
   melee hit = clamp(75 + MeleeHit + CombatSkill, 5, 100)
   crit = clamp(appropriate crit stat + CombatSkill × 0.25, 0, 100)
   critical damage = ordinary damage × 1.5 (rounded down)
   ```

   A shooter with no skill/stat bonuses has 75% accuracy at distance 1 and 50% at distance 6, before defender dodge. Keep the existing hit/crit skill coefficients and use these numbers as tunable defaults. Use the existing Euclidean distance for the range check and `Math.Ceiling(distance)` when passing integer tile distance to the chance formula. Update the distance-independent `GetHitChance(attacker)` overload to represent distance 1 if it is retained for item details. Animal attacks already specify their own hit/crit chances (75/10), and unarmed attacks specify 100/0. Use those existing values for their base probabilities.
2. Add the distance parameter to `RangedWeapon.GetRangedAttack` and `Character.GetRangedAttacks`, plumbing it through `BaseHumanoid`, animal implementations and test fixtures. `BaseHumanoid.GetRangedAttacks` constructs at most one attack from the main hand. Construct the `Attack` with `AttackType.Ranged`, `DamageType.Physical`, the adjusted weapon damage, computed chances and a copy of `OnHitEffects`, as today. These construction/query methods are side-effect-free. The action owns ammunition removal.
3. Extend `BaseCharacter.ReceiveAttack` to resolve hit chance, dodge chance and critical chance for `AttackType.Melee` and `AttackType.Ranged` before applying the existing resistance and HP calculations. `CharacterStat.Dodge` already increases with agility and the Evasion skill. Treat the defender's dodge as a separate probability after the accuracy roll, and roll for a critical hit only after the attack successfully hits. Use the shared `Rng.Int` helper with inclusive 1-100 rolls and integer percentages clamped to 0-100. Magic and on-hit damage retain their current direct-damage paths. The unfinished item-throwing action also uses `AttackType.Ranged` with 200 hit chance and zero crit, so its accuracy roll succeeds and the defender can still dodge it.
4. Add `Missed` to `AttackResultType` and return it with 0 damage for a failed accuracy roll. Use the existing `Dodged` result when the dodge roll succeeds. Add an `IsCritical` flag to `AttackResult`, keeping successful normal and critical hits of type `Hit`. Update state-compatible constructors/properties as needed. `ReactToAttacker` should run on misses and dodges as well, so an attempted attack provokes the same hostility as a hit. Attackable objects retain their own implementations (e.g. the campfire negates an attack and goes out).
5. Critical hits use the same resistance, death and hostility flow as normal hits. On-hit enchantments run once after `AttackResultType.Hit`, including crits. The existing weapon-specific attack formulas and Arcanist enchantment remain the source of the effects. Update melee combat presentation and affected tests too, since activating melee accuracy, dodge and crit changes existing combat. Shield block remains a separate future combat mechanic.

### Shared prediction of the attack outcome

1. Add a pure calculation in GameRules `Combat/` that takes the generated `Attack` and its defender, returning the accuracy, dodge and crit probabilities and predicted damage for a normal or critical hit. Extract/reuse the resistance and critical-damage calculations from `BaseCharacter.ReceiveAttack`. The combat resolver and UI forecast must share these calculations, so the display describes the probabilities actually rolled by the server. Reading a prediction must have zero side effects, including RNG use or ammo consumption.
2. Derive the three values shown in the right panel as follows, using probabilities in the interval 0-1:

   ```text
   effective hit = accuracy × (1 - defender dodge)
   effective crit = effective hit × critical chance given a hit
   expected damage = effective hit × ((1 - critical chance) × normal damage
                                      + critical chance × critical damage)
   ```

   `normal damage` and `critical damage` use the defender's actual resistances, with the same integer truncation as combat. The critical chance displayed is the probability of a critical hit per attack attempt, while the weapon's crit stat is the conditional chance used after a hit. A miss or dodge contributes zero expected damage. For example, with 75% accuracy, 20% dodge, 10% conditional crit chance, 40 normal damage and 60 critical damage, the panel shows **Hit 60%, Crit 6%, Expected damage 25.2**.
3. Account for predictable immediate weapon on-hit damage, such as `DealDamageOnHitEffect`, in the normal/critical outcomes, with its own damage type and resistance. It triggers only when the initial attack leaves an attackable target. Use a read-only way of obtaining damage from such effects within the rules so GameRules has no dependency on Demo's concrete enchantment types. Display expected damage as the predicted damage dealt (the existing `AttackResult.DamageDealt` convention, including overkill). Special attackable objects with their own resolution, such as a campfire, show their appropriate zero-damage outcome.
4. Build the forecast from the same attack construction as execution. One ranged attack always has one prediction. For dual-wielded melee, show compact per-weapon predictions because each weapon has its own accuracy, crit and damage. Each is the potential strike against the current target (the second may be skipped if the first kills it). For a single melee or unarmed attack, show the same three values as for ranged.

## 6. Ranged action and validation (GameRules)

Add `Characters/Actions/RangedAttackAction.cs` implementing `CharacterAction`, following `MeleeAttackAction` and `CastTileTargetAbilityAction`. The constructor is `RangedAttackAction(Point target, TileInhabitant intendedTarget = null)`, with matching public properties for serialization. Every shot uses `BodyPart.MainHand`. The UI and AI create this action for characters that can equip a ranged weapon and carry ammunition, so the action can use the humanoid equipment and inventory interfaces directly.

### Validate

1. The main hand contains a `RangedWeapon`. Return a typed invalid result, such as `NoRangedWeaponResult`, if the weapon is absent or has been replaced by other equipment while choosing the target.
2. The tile contains a live/attackable inhabitant other than the performer, and `World.IsIntendedTarget` confirms the originally aimed-at inhabitant is still present (`InvalidTargetResult`). This covers the ordinary continuous-time race where the target moves or another inhabitant takes its place.
3. The actual current distance is within `GetRange(performer)` (`OutOfRangeResult`) and `World.CanSee(performer, Target)` succeeds (`OutOfLineOfSightResult`).
4. At least one item in the shooter's inventory matches `AmmoType`. If the inventory is empty or only contains the other ammunition type, return `NotEnoughAmmoResult`, a parameterless record deriving from `ActionResult`, like `NotEnoughResourcesResult`.
5. Otherwise return `SuccessfulActionResult`. Validation is read-only and can be used repeatedly by the UI and AI. As requested, performer type is assumed by the action's entry points and has no separate validation result.

### Perform

1. `TurnProcessor` already validates immediately before `PerformAction` on the authoritative world. Resolve the main-hand weapon, target and first compatible inventory item using that current state and the same criteria as validation.
2. Build the attack at the actual distance using the main-hand-only ranged attack construction, then remove exactly one matching ammunition item from the performer. Do this once per shot, before resolving the hit, so a miss, dodge, crit or a negated attack still spends the ammunition.
3. Call the target's `ReceiveAttack(attack, world, eventBag)`. Insert a new `RangedAttackEvent(attacker, target, attackResult)` at the event index from before the call, as `MeleeAttackAction` does, to present the shot before its damage/death/hostility consequences.
4. Apply on-hit effects only for `Hit`, following melee's pattern.
5. `ConsumesTurn` returns true and `GetActionCosts` returns an empty dictionary. An unsuccessful `Validate` prevents `Perform` entirely, so no ammo is removed, damage applied or combat event emitted. A player can select another action under the existing turn handling. NPCs should avoid choosing invalid shots in the first place.

## 7. Player input, presentation and NPCs

### Player

1. Extend `AttackState` to check the main-hand weapon before the melee adjacency check. When it contains a ranged weapon, submit `RangedAttackAction(tilePosition, target)` through `GameSession.SubmitAction`. Keep the existing target cursor, hover details, cancel keys and `RefuseIfTargetMoved` handling, including the target identity captured from `GetKnownInhabitantAt`.
2. Allow the ordinary action validation to report out-of-range, out-of-sight and insufficient-ammo results. This ensures these results come from the same rules for single-player and multiplayer, even when the target or inventory changes between selection and execution.
3. `WalkCommand` continues to submit melee attacks when walking into hostile inhabitants, so the player can choose to fire explicitly with F or close in and deal melee damage.
4. Add `RangedItemDetailsWriter` alongside `MeleeItemDetailsWriter`, used in inventory, starter equipment, trading, looting, stash, stealing and item/ability target lists that currently show melee details. Show adjusted damage, weapon range, ammunition name, available quantity (for the viewing hero), point-blank hit/crit chance and on-hit effects. Use the existing details-writing and localization helpers.

### Attack preview in the right-hand panel

1. Extend `InhabitantInfoScreen` with an optional attack-preview section below the target's existing name, resources and faction/hostility details. For the attack currently aimed at the hovered target, show effective hit chance (including its dodge), effective critical-hit chance, and expected damage. Suggested labels are `Hit: 60%`, `Crit: 6%` and `Exp. damage: 25.2`, with localized equivalents. Use the GameRules prediction from section 5 to populate these values.
2. On entering `AttackState`, immediately evaluate `MapScreen.HoveredPosition` if the mouse is over a tile. On hover, use the same `GetKnownInhabitantAt`, main-hand weapon selection, distance and action validation as a click. Build the melee or ranged attack forecast against that inhabitant. If the action is invalid, show the corresponding localized reason instead of damage and chance values, keeping the existing known-inhabitant information. An empty tile, hidden tile, the hero's own tile or mouse exit clears the attack preview.
3. Recompute the preview after world updates, including when the mouse is stationary. `MainScreen.UpdateUI` already calls the active state's `OnTileMouseOver` for the current hovered position, and `MainScreenState.OnWorldUpdated` is available for updates during event presentation. Use these hooks so changes in the target, hero position, weapon, ammo, dodge, resistance or buffs cannot leave stale numbers on-screen. Preserve `RefuseIfTargetMoved` when a player eventually clicks.
4. Clear the preview when `AttackState` is deactivated (shot submitted, Escape/F cancellation, map transition or the hero's death). Follow `InhabitantInfoScreen`'s existing `_shown`/`HideTheOnesNotShown` pattern and update controls only when the displayed values change. The current panel uses 22-character labels and reserves the bottom rows for time controls. Fit all three values there, using compact per-weapon rows when melee has two attacks, and verify the labels in English and Spanish with `TextLimitsTests` and the real panel dimensions.
5. Add headless `InhabitantInfoScreenTests` and `TargetingStatesTests` for correct numbers (especially nonzero dodge and resistance), melee versus ranged equipment, preview updates after a target moves or equipment/attributes change, no ammo/out-of-range cases, mouse exit and cancellation. Verify that hovering and repeatedly refreshing consume no ammo, perform no attack and make no random rolls.

### Events and messages

1. Add `RangedAttackEvent` in GameRules `Events/` and `RangedAttackEventPresenter` in Application `EventPresentation/Presenters/`. The presenter is discovered by `EventPresentationEngine` automatically. Use the short target impact animation pattern from `MeleeAttackEventPresenter` initially, with distinct logged messages for shots, misses, dodges and crits. Update the melee presenter to report its newly resolved outcomes too. Respect map visibility, camera position and event ordering. A short presentation keeps continuous-time tick pauses comparable to melee attacks.
2. Map `NotEnoughAmmoResult` in `ErrorTexts.Get(ActionResult)` to `log-action-not-enough-ammo`. Add the English and Spanish texts to `log.ftl`, e.g. “You don't have enough ammunition” / “No tenés suficiente munición”. Include a message for the missing ranged weapon result if a new result type is introduced.
3. Localize the new combat messages, ranged item details and attack preview labels in the appropriate `log.ftl` and `ui.ftl` files according to [the localization guide](../Localization/Guide.md). Extend localization text-limit tests for fixed-size labels and interpolation samples.

### NPCs

1. In Demo `AttackBehavior.FollowTarget`, attempt a ranged action against the current target when the performer is equipped with a main-hand ranged weapon. The AI can check equipment availability through the `Humanoid`/`Equipper` interface while choosing an action, since it also drives creatures. Use the action's shared validation for visibility, range, ammunition and attackability. If valid, reset blocked-action tracking and fire. Otherwise use the current adjacent melee or pursuit logic. The NPC can continue fighting after spending its last shot.
2. Update `AttackBehavior.CanReach` to consider a valid shot as a reachable target. This matters for sentries or traders that cannot move and for targets that cannot be reached by walking but can be shot.
3. Ammo can be assigned through the existing humanoid equipment/inventory blueprints when ranged NPC loadouts are desired. The same inventory and action rules apply to players and NPCs.

## 8. State capture, saves and multiplayer

1. Keep ammunition as regular restorable item entities. `BaseHumanoid` already captures and restores its inventory and equipment. The existing state tracker should capture the removal of the consumed ammo entity and the resulting character state. `WorldGenerator.CreateItemTypes` discovers concrete item types by reflection.
2. The weapon's fixed `AmmoType` can be derived from its concrete class, like its combat skill. `StateValues` handles primitive values, entity references and convention-based value objects, while raw `System.Type` is unsuitable for a captured value. Store only the target tile and intended target in the ranged action. Resolve the live main-hand weapon and its ammunition compatibility on the server.
3. `BaseRangedWeapon.CaptureState` currently records material and on-hit effects but omits `_baseRangedDamage` and `_baseRange`, even though both can change with the existing `Alter...` methods. Persist these two mutable values and restore them using `StateReader.Has` to allow a missing field to retain the constructor default.
4. `GameTypeNames` discovers GameRules and Demo types; the new action, event and result are convention-based values whose constructor arguments must match public properties. Verify their round trips through `StateValues` and `StateJsonSerializer`, including a critical result. Use the existing `SubmitAction`, `ActionRejected` and `StateUpdate` flows.
5. Verify the server resolves each shot once, consumes ammo once and sends the resulting state and combat event to every client, in both time modes. A failed ammo check is delivered as the typed action rejection and displayed through `ErrorTexts`. The client calculates the preview from its synced world using the same pure rules. The build already has save/protocol version checks in `SaveGameFolder` and `GameProtocol`, which apply to the new content as well.

## 9. Implementation and verification checklist

Check each item as its implementation and relevant verification are completed. Check the parent phase once all of its items are done.

- [ ] **Phase 1 - Ammunition, ranged weapon association and balance** (sections 3-4)
  - [ ] 1.1 Add the Arrow and Bolt item types, category, identities, English/Spanish texts and glossary entries.
  - [ ] 1.2 Associate arrows with bows and bolts with crossbows, and use main-hand-only ranged equipment/attack construction. Update the weapon fixtures and replace the dual-ranged-wielding expectation in `BaseHumanoidTests`.
  - [ ] 1.3 Apply the agreed damage values. Verify the ten weapons, group averages, material/condition/quality bonuses and damage/range modifiers in `BaseRangedWeaponTests`.
  - [ ] 1.4 Verify item registration, inventory stacking and starter equipment offers via the existing content and `StarterCharactersTests`.
  - [ ] 1.5 Add arrows and bolts to Rickard's existing inventory and buying policy. Verify ammunition quantities and normal trading via `TraderBlueprintsTests` and `TradersTests`.
- [ ] **Phase 2 - Combat resolution and shared attack prediction** (section 5)
  - [ ] 2.1 Implement distance-sensitive ranged accuracy and initial melee/ranged hit chances, using the existing stat and skill bonuses.
  - [ ] 2.2 Resolve accuracy, defender dodge and crit for melee/ranged attacks, with correctly rounded damage after resistance.
  - [ ] 2.3 Add miss/dodge/critical result handling, hostility on unsuccessful attacks and on-hit effects on successful hits.
  - [ ] 2.4 Implement the pure prediction of effective hit, effective crit and expected damage, including predictable on-hit damage.
  - [ ] 2.5 Verify probability boundaries, combined nonzero hit/dodge/crit, resistance, lethal damage, normal and critical outcomes, and absence of RNG or mutations during forecasts. Update affected `BaseCharacterTests`, `BaseHumanoidTests`, weapon, combat, animal, melee action and enchantment tests.
- [ ] **Phase 3 - Ranged action and turn execution** (section 6)
  - [ ] 3.1 Implement `RangedAttackAction` using the main hand, target, distance and visibility, intended-target and ammunition checks.
  - [ ] 3.2 Add `NotEnoughAmmoResult` and resolve one ammo item per valid shot, including misses, dodges, crits and negated attacks.
  - [ ] 3.3 Emit ordered ranged attack and consequence events, run on-hit effects, and end the shooter's turn on a fired shot.
  - [ ] 3.4 Add `RangedAttackActionTests` and engine-level checks for last/wrong/missing ammunition, range and diagonal boundaries, blocked sight, moved/replaced target, missing equipment and no mutation on invalid actions.
- [ ] **Phase 4 - Attack targeting, right-panel preview and presentation** (section 7)
  - [ ] 4.1 Connect F targeting to `RangedAttackAction` or `MeleeAttackAction`, as appropriate, and retain click/cancel/stale-target handling.
  - [ ] 4.2 Show hit chance including enemy dodge, critical chance and expected damage on the right panel for the hovered target (both melee and ranged).
  - [ ] 4.3 Refresh the preview when the world changes and clear it on invalid/unknown targets, mouse exit and end of targeting. Verify compact dual-melee display and localized invalid-action feedback.
  - [ ] 4.4 Add the ranged item details writer, combat event presenter, melee outcome presentation and English/Spanish log/UI texts.
  - [ ] 4.5 Verify `TargetingStatesTests`, `InhabitantInfoScreenTests`, input/command, item detail, localization and identity tests, including panel size and hover refresh with no ammo or RNG consumption. Check the visible panel in-game for both languages.
- [ ] **Phase 5 - NPC ranged attacks** (section 7)
  - [ ] 5.1 Extend `AttackBehavior` and its target-reachability check to use valid main-hand shots, including stationary NPCs.
  - [ ] 5.2 Verify the NPC spends its ammunition and falls back to its existing melee/pursuit behavior when it cannot shoot.
- [ ] **Phase 6 - Persistence, multiplayer and documentation** (section 8)
  - [ ] 6.1 Capture/restore ammo items, Rickard's ammunition stock and ranged weapon modifiers.
  - [ ] 6.2 Verify round trips for the ranged action, event, miss/dodge/critical results, `NotEnoughAmmoResult` and ammunition inventory deltas.
  - [ ] 6.3 Exercise valid shots, zero-ammo rejection and moved targets through the server and clients in both time modes. Verify the client preview and inventory agree with the authoritative state.
  - [ ] 6.4 Run the involved automated tests following the repository's testing conventions. Update the architecture reference for the new combat rules, preview, ranged action and ammunition, including removing the completed distance-based hit chance method from the unfinished list.

The feature is complete when a player can acquire a bow or crossbow and its ammunition from Rickard, select an attackable target with F, see the predicted hit/crit chances and expected damage in the right panel, fire the shot and expend one appropriate ammunition item. Once the last item is spent, the next otherwise valid shot must return `NotEnoughAmmoResult` without attacking. NPCs can use the same action, and the result and inventory changes must be visible consistently to all clients.
