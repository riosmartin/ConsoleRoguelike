# Skill roster and profession expansion

**Status:** Roster cleanup implemented and verified. The remaining gameplay design incorporates the approved decisions. Section 7 records the decisions and provisional defaults for implementation.

## 1. Scope and current roster

The game now has the following 21 skills, in the order requested. The obsolete Unarmed Combat, Throwing, Shields, Legerdemain, Evasion and Crafting entries are removed. Dual Weapons becomes Dual Wielding, Persuasion becomes Trading, Athletics takes the dodge-training role, and Alchemy, Smithing, Cooking and Survival divide the former general crafting progression. Character state uses protocol version 9.

| # | Skill | Current or planned role |
|---|---|---|
| 1 | Red Magic | Elemental magic, existing spells and mana progression |
| 2 | Blue Magic | Magical manipulation, existing spells and mana progression |
| 3 | Green Magic | Nature and recovery, existing spells and mana progression |
| 4 | Black Magic | Corruption and life drain, existing spells and mana progression |
| 5 | Swords | Sword combat |
| 6 | Axes | Axe combat |
| 7 | Blunt Weapons | Blunt combat |
| 8 | Daggers | Dagger combat |
| 9 | Bows | Bow combat |
| 10 | Crossbows | Crossbow combat |
| 11 | Dual Wielding | Fighting with a weapon in each hand |
| 12 | Heavy Armor | Heavy armor use |
| 13 | Light Armor | Light armor use |
| 14 | Alchemy | Crafting and drinking potions |
| 15 | Perception | Awareness and vision |
| 16 | Trading | Buying and selling; Bartering |
| 17 | Sneaking | Stealth, detecting stealth and backstabbing |
| 18 | Athletics | Movement, dodging and digestion |
| 19 | Smithing | Crafting weapons, armor and metallic goods |
| 20 | Cooking | Preparing food, dishes and drinks |
| 21 | Survival | Wilderness movement, gathering and survival crafting |

The roster cleanup reuses existing action entry points. Unarmed attacks remain possible with their normal damage and accuracy and award no weapon XP. Theft remains available and retains its existing indirect Sneaking XP. The implementation will restore a per-level Stealing bonus to Sneaking as approved. Trading retains Bartering and trade XP. Athletics inherits existing defensive XP, with +0.2 percentage points of dodge per level. Sneaking's implemented per-level stats now match +1 Stealth, +1 StealthDetection and +2 BackstabPower.

Recipe categories currently redirect the old direct Crafting XP and the general skill contribution to recipe quality to the corresponding profession. The current weapon and armor crafting XP and quality bonuses are transitional; the approved Smithing policy below replaces them. The current shared CraftingPower stat still contributes to all crafting. Recipe categories Wands and Scrolls retain their school-specific contributions. Existing starter recipes are displayed at level 0 under their corresponding profession.

The approved gameplay additions and provisional balance defaults below are the scope of the next implementation. Skill prerequisites continue to be independent per definition. Recipes use base level and previously learned recipes are permanent; active/passive skills use effective level, including equipment and passive bonuses.

## 2. Profession training and crafting

1. **Alchemy.** Successful crafting awards 16 direct Alchemy XP. Drinking a potion awards 2 XP when it restores a resource or applies an effect. Add PotionEfficiency as a character stat with a base of 0 percentage points. Multiply the potion's existing quality/condition-adjusted effect by (1 + PotionEfficiency / 100), then round and clamp to the actual missing resource amount. Use the same calculation for inventory descriptions and previews. Apply it once to every affected resource, and publish actual restoration using the existing potion event. Potion quality gains the same provisional +0.25% per effective Alchemy level as other professions.
2. **Efficient Potions** is an Alchemy passive unlocked at effective level 25. It grants +25 PotionEfficiency using the existing reversible passive system. A character who loses the required effective skill loses its bonus immediately. The extra potion production passive has been dropped from the feature.
3. **Potion of Light Healing.** Add a level-0 Alchemy recipe consuming one Empty Flask and one Aloe Vera, requiring a water crafting source. The flask does not contribute to recipe quality, following BluePotionRecipe. The potion restores a base of 10 HP before the existing condition/quality scaling and PotionEfficiency. It is consumed on use and returns an Empty Flask. For a 10 HP adjusted potion, the passive increases restoration to 12.5 HP before the chosen integer rounding and actual missing-HP clamp. Reuse BasePotion, resource restoration, the crafting planner and recipe/ability identity conventions. Aloe Vera is a new ingredient; initially guarantee stock at the Alchemist through the existing daily restocking blueprint, with a provisional stack of 10. Wilderness acquisition can be added later using the resource system.
4. **Smithing.** Weapons, armor and metallic goods use base Smithing requirements. Remove weapon and armor skill requirements from their recipes, including the current Swords requirements. Existing recipe items remain a permanent alternative for learning their recipes. Award direct Smithing XP for these crafts. Give +0.25 percentage points of quality bonus per effective Smithing level, using the existing quality and condition calculations. A corresponding combat/armor skill contributes a very small extra quality bonus, provisionally +0.05 percentage points per effective level (5% at level 100), independent of recipe eligibility. Crafting these products trains Smithing; combat and armor training stays with the corresponding gameplay actions. Retain the existing generic CraftingPower stat and recipe attribute multiplier for its current contribution. Profession and combat-skill bonuses are added separately so their specified coefficients stay predictable. Wands and scrolls continue to use their relevant magic school; mixed-material weapons and armor are classified under Smithing.
5. **Cooking.** Direct XP for successful food, dish and drink recipes. Apply +0.25 percentage points of quality bonus per effective Cooking level. Preserve the current average of eligible ingredients, condition, quality cap and consumption/container handling.
6. **Survival crafting.** Direct XP for survival recipes including campfires, rope, arrows, bolts and tents. Retain +0.25% quality bonus per effective Survival level as the provisional profession coefficient. Add an explicit recipe profession property to support shared or mixed-material categories. Keep skill-based recipe unlocks on base level and quality bonuses on effective level.

### 2.1 Initial recipe requirements

| # | Profession | Starter recipes (base level 0) | Higher thresholds |
|---|---|---|---|
| 1 | Smithing | Existing metal ingots, short sword, simple dagger, hand axe and basic metal tools using current item and material classes | Existing Long Sword 15 and Great Sword 25 transfer to Smithing; advanced armor/weapons have individually defined levels |
| 2 | Alchemy | Potion of Light Healing; red, blue, green and black mana potions using the existing colored berry recipe pattern | Advanced potions later |
| 3 | Cooking | Existing cooked fish and cooked meat; basic meals and drinks as selected for the starter set | Multi-ingredient and advanced meals later |
| 4 | Survival | Campfire Kit, torch, water flask, arrows, bolts | Rope at 0; tent at a provisional level 10 |

The current Blue Potion recipe uses three Blue Berries, one Empty Flask and water. Use the equivalent colored berry for the other three basic mana potion recipes. All level-0 recipes are available from character creation and appear under their profession in the Skills screen. For initial new Smithing recipe ingredients, follow the current metal-ingot weapon recipes and the existing materials supported by the product; keep the basic item set small enough to balance through play.

## 3. Sneaking and timed effects

### 3.1 Existing Buff system and extension

1. The repository already has Buff in Characters/Buffs/Buff.cs and a dictionary of active buffs in BaseCharacter. AddBuff, RemoveBuff, ReplaceBuff and HasBuff operate by concrete buff type. CaptureState/RestoreState already serialize the buff collection alongside derived stats. Existing BaseCharacterTests verify adding, removing, replacing and detecting entries. Buff itself is an empty class. Add/remove/replace currently apply no mutations or events, and the StartTurn/EndTurn hooks are placeholders. Thus the storage and serialization foundation exists, while gameplay effects and durations require implementation. Reuse this foundation.
2. Extend Buff instances with stable identity/type, source if relevant, applied and expiry rounds, reversible mutations, and any captured values needed to reverse their exact effects. A buff can derive a multiplier dynamically from its type when queried. Extend BaseCharacter's existing lifecycle methods to apply, remove and replace effects, emit localized lifecycle events and expose the active collection to rules/UI. Keep distinct buff types active simultaneously as approved. Recasting the same type refreshes/replaces the instance and duration, without duplicating its mutation or transiently clamping resources; this is the provisional same-type policy. The existing type-keyed collection already supports that approach.
3. Timed buffs are active until CurrentRound reaches their expiry round, computed as cast round plus duration. Three-turn buffs last three world rounds, four-turn buffs last four. World.AdvanceRounds currently jumps directly to the destination or next daily boundary. Extend that path to process due buff expiries before scheduled daily changes and before actions resume, including during rest, for players and inhabitants of all loaded maps, including dead players and off-map characters. Use the earliest due expiry as an advancement boundary where its effect could influence another event. Include affected remote maps in synchronization. Avoid relying on individual StartTurn/EndTurn hooks for elapsed time, since sleeping and off-map characters may not play turns.
4. Reuse CharacterMutator for fixed stat/attribute/resource/skill changes and the passive mutation batching system for compound changes. Distinct buffs stack with each other, equipment and eligible passives. Cloak of Shadows needs a live dodge multiplier, so compute it in the shared attack-resolution calculation instead of applying a one-time approximation. Use existing stat queries and passive reconciliation when skill bonuses change.
5. Serialize all buff instance state using the existing state capture mechanism alongside the already mutated stats. On restoration, reconstruct the entries without replaying their mutations. The authoritative server expires buffs and sends state/events; clients use the captured state for display, targeting and predictions. Content changes require the normal protocol-version update. Effects already cast last independently of later changes to the caster's skill. Show buff names and remaining time in the character status/details UI, with bilingual identities.
6. Verify add, duplicate, replace, remove, stack, expiry at the exact round, cast round behavior, skill/equipment changes during effects, current-round save/load, death, remote map expiry, reconnect, rest jumps across multiple expiries and three-player state synchronization. Preserve the existing collection API behavior where useful; extend existing membership tests with actual mutation and lifecycle assertions.

### 3.2 Stealth

1. Stealth is an ongoing character state represented by a buff with no scheduled expiry. The Stealth ability enters it and a command ends it. Starting the exit cooldown occurs when stealth is removed by an attack or voluntary exit, so extend the existing successful-cast cooldown policy for this toggle. Use the existing geometry and lighting visibility calculation and add observer-specific character awareness. Hidden creatures still occupy their tiles. Party members always see each other and the local player sees their own state.
2. Detection uses one authoritative server roll per unaware eligible observer/stealthed target per world round, with a first roll on new exposure. Once an observer detects a target, retain that awareness while geometric visibility continues. When line of sight is lost, retain the last known location and check detection on renewed exposure. Repeated UI refreshes and AI queries read the same result. The approved baseline is probability in percent = clamp(50 + observer.StealthDetection - target.Stealth - distractionPenalty, 5, 95), with a 40 percentage point penalty when the observer is chasing or fighting another target. Apply it only where geometric visibility permits a detection roll. Provisional adjustments: darkness grants +15 effective stealth and immediately adjacent observers gain +20 effective detection. Keep these modifiers explicit for balancing.
3. CharacterDetector and AttackBehavior currently use World.GetVisibleCharacters and tile CanSee; HuntBehavior can select living players by position without checking awareness. Update all acquisition/chase routes to use observer-specific awareness and last known positions. A character who loses awareness can investigate the last seen tile and then resume normal behavior. Preserve hostility.
4. In multiplayer, share party detection of other characters for display/selection while each NPC and attacker retains its own awareness, including for backstab. Rendering, targeting and aim validity use the same detection result. If a hidden occupant blocks a step, reveal it to the moving character and reject the blocked movement. No additional roll is triggered by drawing or hovering a tile.
5. Award the approved 2 Sneaking XP once per successful normal stealth movement near at least one hostile observer who remains unaware of the mover. No XP while stationary, and a crowd still counts as one training action. Retain the existing indirect theft XP and restore a provisional +1 Stealing per effective Sneaking level, alongside the existing +1 Stealth and +1 StealthDetection.
6. Set the existing BackstabPower stat's base value to 100 percentage points, plus 2 points per effective Sneaking level. At attack initiation, capture whether the attacker was stealthed and the target did not detect them. Immediately remove stealth, including when the attack misses or is dodged. Use the captured awareness for that attack before the reveal.
7. Apply the BackstabPower bonus before resistance, resilience and final rounding in the standard attack calculation. Melee multiplier = 1 + BackstabPower / 100. Ranged multiplier = 1 + BackstabPower / 200. At base power, a 20-damage normal melee strike becomes 40; a 20-damage ranged strike becomes 30. At 140% BackstabPower, the corresponding multipliers are 2.4 and 1.7. Apply the bonus only to the opening weapon strike, and let subsequent dual-wield strikes/on-hit effects resolve normally after reveal. Magic and secondary damage effects use their existing damage calculation. Include the captured context in predictions for eligible aimed attacks.

### 3.3 Sneaking active abilities

| # | Ability | Proposed unlock | Proposed cooldown | Effect |
|---|---|---:|---:|---|
| 1 | Stealth | 1 | 5 rounds after leaving | Enter stealth and begin observer detection |
| 2 | Shadowstep | 20 | 15 rounds | Move to the farthest free adjacent tile of a selected character; strike if hostile with +20 accuracy and +20 crit percentage points |
| 3 | Cloak of shadows | 35 | 20 rounds | Double dodge chance for 3 rounds |

Shadowstep should select the farthest eligible destination from the caster's current position, use stable coordinate ordering for ties, require a visible target within a range of 4, and avoid closed shop doors, transition tiles and occupied/unwalkable positions. Recalculate destination at execution. Use the standard melee attack procedure after moving so normal combat, on-hit effects and XP apply. The target's hostility and awareness are evaluated at execution. Use the caster's normal main-hand melee strike (or off-hand melee weapon if appropriate, otherwise unarmed attack), with +20 accuracy and +20 critical chance percentage points. A hostile target triggers the strike and immediately ends stealth, while its pre-reveal awareness determines backstab eligibility. A friendly target triggers movement only. This is the provisional single-strike policy and the destination is measured from the caster's original tile. For Cloak of shadows, apply a multiplier in the dodge calculation to the character's current dodge so equipment or another effect changing dodge while it is active is reflected immediately. Cap final dodge at 100%. The current GetDodge truncates the stat to an integer and Roll uses integer percentages; use fractional probability for dodge and the matching prediction so Athletics' 0.2% per level and Evasion's 0.5% per level have their intended effect.

## 4. Athletics and Survival

### 4.1 Movement, digestion and gathering

1. Athletics gains +0.2 percentage points of dodge per effective level. Award 1 XP per 5 successful normal WalkAction steps and 16 XP on a dodge. The remaining interim hit-based Athletics XP will be removed, following the approved movement-and-dodge training routes. Use a persisted step-progress counter because fractional XP cannot be awarded by the integer XP API.
2. Add Digestion as a CharacterStat with +0.25 percentage points per effective Athletics level and per effective Survival level. Hunger resistance is clamped to 0–100%. Replace the current food-loss modulus check in PlayerCharacter.ProcessFoodConsumption with a persisted fractional food-consumption accumulator. Each ordinary turn adds the base food cost per turn multiplied by (1 - Digestion / 100). When enough accumulates, consume whole food units and retain the remainder. This gives deterministic savings: 50% Digestion halves long-term food drain; 100% consumes none. Preserve the current no-hunger-during-rest policy. At 100% Digestion, starvation causes no damage even if Food is already zero. Below 100%, retain the existing per-turn starvation damage once Food reaches zero. Treat that existing direct HP loss as true damage; Digestion is the explicit protection against it.
3. Survival gains small XP for successful normal walking on designated wilderness maps (1 per 5 steps, independently of Athletics), 4 XP per successful fishing, mining or woodcutting operation, and normal direct XP for survival recipes. Add a map classification rather than deriving wilderness solely from its display name. Classify outdoor forests and countryside as wilderness, with caverns included provisionally as natural terrain and constructed dungeons excluded. Count a normal border-crossing step once for the mover, excluding automatic party repositioning. Teleportation, forced displacement, map travel repositioning and resting do not award walking XP.
4. GatherAction currently depletes a node with a 50% random roll after a successful resource harvest. Add GatheringPower as a CharacterStat with +1 percentage point per effective Survival level. Use exponential halving for the requested diminishing returns: depletion probability = base probability × 0.5^(max(0, GatheringPower) / 100). This matches the examples exactly:

   | Gathering Power | Relative reduction | Final depletion chance (50% base) |
   |---:|---:|---:|
   | 0% | 0% | 50% |
   | 50% | 29.29% | 35.36% |
   | 100% | 50% | 25% |
   | 200% | 75% | 12.5% |

   Evaluate on the server after successful gathering, preserving tool wear and resource quality. Update the gathering preview to show the resulting chance.

5. Existing maps replenish natural creatures at 06:00. Add a separate resource-node schedule at the same daily boundary, including trees, fishing spots and mineral veins. Record each depleted node's type, original position and map in persisted regeneration records. At dawn replace each queued node with a new ID at a randomly selected valid site on that map. The old position is excluded from that node's replacement, and exclude all sites depleted in the pending batch while placing replacements. Reuse the existing terrain-specific generation rules: veins on suitable cavern walls adjacent to reachable floor, trees on appropriate land, fish on appropriate water. Prevent overlap with existing entities, structures, doors and exits. If no legal new site exists, retain the record for a later dawn. Allow regeneration on occupied maps at legal sites away from the party and preferably outside its current view. Send affected map/entity updates to all clients. The random result is chosen on the server and captured in world state. Resources have their own policy; natural creature respawn retains its occupied-map restriction.

### 4.2 Athletics active abilities

| # | Ability | Proposed unlock | Proposed cooldown | Effect |
|---|---|---:|---:|---|
| 1 | Evasion | 10 | 10 rounds | Add 20 + 0.5 × effective Athletics percentage points of dodge for 3 rounds |
| 2 | Leap | 20 | 10 rounds | Jump to a valid tile up to 4 tiles away |
| 3 | Adrenaline Rush | 35 | 20 rounds | Add 25 percentage points of Resilience and critical chance for 4 rounds |

1. Evasion can use a timed flat dodge modifier calculated at cast. Cloak of shadows doubles the current dodge, so the suggested combination is (base dodge + flat bonuses) × multiplier with a final 0–100% clamp. Distinct buffs stack as approved; the flat bonus is applied before the Cloak multiplier.
2. Leap uses tile-target validation shared with Shadowstep. Choose a walkable, unoccupied tile within range and line of sight, avoid exits and closed premises, and move using a teleport event so all clients update immediately. Allow jumping over water and small obstacles, including ordinary occupied intermediate tiles. Require an unobstructed trajectory with respect to walls, closed doors and other solid barriers, and a visible, walkable, unoccupied landing. Leap does not activate travel transitions or move the rest of the party. No walking XP is granted for either jump technique.
3. Add Resilience as a percentage stat and apply it after typed resistance and crit/damage calculation in AttackResolution. Use the same modifier in damage prediction. Clamp at 0–100%, round once at the end of damage calculation. Resilience reduces all typed damage except DamageType.True, including physical, magical, phantasmal, environmental and on-hit damage. BaseDamage after ordinary mitigation is multiplied by (1 - Resilience / 100), with the final result rounded once. DamageType.True bypasses both ordinary resistance and Resilience, even if AttackType differs. Apply the shared calculation to AttackResolution and its prediction path, including DealDamageOnHitEffect predictions. Classify any direct environmental HP damage so the same rule applies; starvation is treated as true damage as specified above. 100% Resilience prevents all non-true damage. Adrenaline Rush grants +25 percentage points to both melee and ranged critical chance through its buff.
4. All proposed techniques consume a turn and use existing per-character cooldown machinery. Validate eligibility, target, position and cooldown at execution to handle ordinary multiplayer races.

### 4.3 Camping and survival abilities

1. Campfire Kit, arrows and bolts are level-0 Survival recipes. The existing kit already crafts from two logs and creates a temporary campfire; use a survival recipe to make wooden shafts with suitable metal or stone points for ammunition. Add rope from plant fibers or cloth when those ingredients are chosen.
2. Tent is a heavy carryable equipment/item that can be deployed on suitable outdoor tiles. Represent the deployed tent as a persistent map inhabitant with a rest interaction, owner or party usage rule and a pack-up action that returns the item. Design its occupied area/interaction tiles and block placement near exits, premises or resource nodes. Reuse the world time-advance and restoration logic from RestAction rather than copying it. One deployed tent serves the entire party. Its designated footprint/interior has enough walkable positions for the maximum party size; provisionally a 3 by 3 shelter with one occupied interaction tile and eight available positions. Apply the same requirements and capabilities as inn rest: all party members must be alive and inside its designated area, any member may select 4 to 24 hours, recovery is proportional to duration up to full recovery at 8 hours, the world advances, hunger is unchanged, and the party wakes in turn-based mode. The price is zero. Implement the agreed outdoor safety check by rejecting rest when a hostile creature is within a provisional six-tile radius of the tent. Deploy only on suitable outdoor terrain, validate that the complete area is accessible and clear of exits, premises, water and resources, and allow any party member to pack it away when unoccupied. Persist the deployed tent and its area until packed, even if the party travels away or the day changes. The game defines CarryingCapacity and item weights, but currently has no inventory capacity enforcement. A tent can be given a high item weight immediately, and actual encumbrance needs its own agreed mechanic.
3. Survival ability ideas: **Forage** (find berries/food in wilderness), **Field Dressing** (recover a portion of HP outside combat), **Trail Sense** (temporarily extend vision outdoors), **Resourceful Gathering** (temporarily reduce tool wear or depletion chance). Keep these optional until balance and XP routes are agreed.

## 5. Additional recipe and ability ideas

| # | Skill | Recipes or ability ideas |
|---|---|---|
| 1 | Red Magic | Existing Spark Wand, firebolt, flame wall, fire resistance passive |
| 2 | Blue Magic | Existing Mystic Augment, ward, dispel, mana shield |
| 3 | Green Magic | Existing Berrycraft, healing, antidote, roots |
| 4 | Black Magic | Existing Rotting Feast, weaken, life drain, curse |
| 5 | Swords | Existing Precise Slash, parry, riposte, sweeping cut |
| 6 | Axes | Cleave, armor break, execute |
| 7 | Blunt Weapons | Stagger, crushing blow, knockback |
| 8 | Daggers | Quick stab, bleed, exposed weak point, backstab synergy |
| 9 | Bows | Aimed shot, rapid shot, pinning shot |
| 10 | Crossbows | Piercing bolt, steady aim, disabling bolt |
| 11 | Dual Wielding | Paired strike, off-hand parry, passive reduced off-hand penalty |
| 12 | Heavy Armor | Brace, passive resistance while wearing heavy armor |
| 13 | Light Armor | Light-footed passive, defensive sidestep |
| 14 | Alchemy | Approved colored mana potions and Potion of Light Healing; future antidote, multicolor potions and resistance tonics |
| 15 | Perception | Survey area, detect concealed targets, resource awareness |
| 16 | Trading | Passive improved sell value, bulk purchase discount, appraisal |
| 17 | Sneaking | Stealth, Shadowstep, Cloak of shadows |
| 18 | Athletics | Evasion, Leap, Adrenaline Rush |
| 19 | Smithing | Level-0 basic iron ingot, bronze/steel ingots, simple dagger/short sword, axes, metal armor, pickaxe, metal tools, advanced alloy and weapon recipes |
| 20 | Cooking | Level-0 cooked fish/meat, grilled vegetables, stew, soup, beer, herbal tea, higher quality multi-ingredient meals |
| 21 | Survival | Level-0 campfire, torch, water flask and ammunition; rope, tent, improved camping gear; optional wilderness abilities |

The initial recipe set and progression are defined in section 2.1. The remaining ability and recipe ideas are candidates for later content balance.

## 6. Implementation sequence and verification

1. Use the approved decisions and provisional defaults below; extend skill localization and glossary as gameplay becomes available.
2. Implement recipe profession metadata, direct/indirect XP policy, quality coefficients and selected starter recipes, then add Alchemy drinking XP, the level-25 efficiency passive, Potion of Light Healing and Aloe Vera supply.
3. Extend the existing Buff system with exact expiry, stat modifiers, server events, capture/restore, and update character status UI.
4. Implement Athletics movement XP, Digestion, Resilience, Evasion, Leap and Adrenaline Rush. Add Survival wilderness classifications, gathering XP, depletion formula and random-position dawn regeneration.
5. Implement observer-specific stealth, detection, AI awareness, stealth XP, BackstabPower integration and the three Sneaking abilities.
6. Implement tents and wilderness resting using shared resting/world-time logic. Add chosen recipes and optional abilities.
7. Verify per-skill XP awards, failed/invalid action behavior, effective skill changes from equipment and passives, potion previews versus actual restoration, deterministic quality/depletion calculations, buff expiry and resource consumption. Cover old-skill absence in character creation and Skills UI, base-level recipe requirements, simultaneous effects, 100% digestion, probability boundaries and invalid/occupied movement destinations.
8. Test multiplayer with one host and two TCP guests in both time modes, including stealth visibility/targeting, timed effect expiration, skill XP, potion restoration and crafting, item consumption, new saves, rest crossing daily updates and all replicas matching the server. Run the full automated suite and validate the skill screen and status indicators in the actual game renderer.

## 7. Approved decisions and provisional defaults

### Approved decisions

1. **Q1 — Theft.** Retain small Sneaking XP from stealing and a Sneaking-based Stealing benefit. Unarmed attacks remain available without an associated weapon skill.
2. **Q2 — Smithing.** Smithing is the required recipe skill for weapons and armor. Knowledge of the relevant combat skill slightly improves quality and does not gate recipe access.
3. **Q3 — Alchemy.** Potion Efficiency unlocks at effective Alchemy 25 and grants +25 PotionEfficiency. The extra potion passive is removed from scope.
4. **Q4 — Buffs.** Distinct timed buffs stack and durations advance with world rounds, including rest. Extend the existing Buff system as described in section 3.1.
5. **Q5 — Detection.** Use the difference between stealth power and stealth detection, a 40 percentage point distraction penalty, and the proposed observer-based detection approach.
6. **Q6 — Backstab.** Attacking immediately ends stealth. BackstabPower starts at 100%, adds its full value to qualifying melee damage and half its value to qualifying ranged damage.
7. **Q7 — Training.** Athletics and wilderness Survival earn 1 XP per 5 normal steps; qualifying stealth movement earns 2 XP per step; successful gathering earns 4 XP. Useful potion drinking earns 2 XP.
8. **Q8 — Digestion.** At 100% Digestion a character neither loses Food nor suffers starvation damage, including at zero Food.
9. **Q9 — Resource regeneration.** Regenerate depleted resources at dawn at new random valid locations. Use the exponential gathering-power formula previously proposed.
10. **Q10 — Leap and Resilience.** Leap can cross water and small obstacles. Resilience mitigates every damage type except True damage, which bypasses mitigation.
11. **Q11 — Tents.** One tent accommodates the whole party and uses the same restoration, time selector, time advancement, hunger and party-presence requirements as the inn, at zero cost.
12. **Q12 — Recipes.** Basic Smithing recipes and basic mana potions are level 0. Add Potion of Light Healing with one Empty Flask, a water source and one Aloe Vera; base healing is 10 HP. It is included as a starter Alchemy recipe.

### Provisional implementation defaults

The following complete routine balance and placement choices that were not individually specified. They can be tuned later without changing the agreed systems.

1. Smithing combat-skill contribution +0.05% quality per effective level; profession quality +0.25% per effective level. Related combat skills train through their normal combat actions.
2. Restore +1 Stealing per Sneaking level; use the skill unlock thresholds and cooldowns from sections 3.3 and 4.2. Shadowstep range 4 and a single opening melee strike. Distinct buffs stack; recasting the same buff refreshes it.
3. Darkness +15 effective stealth, adjacency +20 detection. Share detected enemies for party selection, and retain individual awareness for backstabs and NPC decisions. A normal attack breaks stealth at initiation, and only its opening strike receives backstab.
4. Natural caverns count as wilderness; constructed dungeons do not. Ordinary walking XP is awarded for actual successful moves, including repeated legitimate movement. Dodges retain their 16 XP; hit-based Athletics XP is retired.
5. Dawn resource relocation works on active and inactive maps when legal positions are available. Avoid visible party-adjacent placement where possible and postpone a regeneration if there is no other valid site.
6. Tent unlock at Survival 10, deployable outdoors using a 3 by 3 footprint, one tent serves up to eight party members. Use a provisional six-tile hostile exclusion radius, heavy item weight, and allow the party to pack up later. Use existing item weights; carrying-capacity enforcement remains a separate mechanic.
7. Initially source Aloe Vera via guaranteed daily Alchemist stock. Basic light healing and colored mana potions use the existing quality/condition scaling and flask-return convention. PotionEfficiency increases numeric potency; timed potion durations can be determined when such potions are designed.

The approved design is ready for implementation using these provisional defaults. The user can revise any of the balance values before work begins or during playtesting.

## 8. Roster cleanup verification

1. The full solution test suite passed all 5,435 tests after the roster, recipe references, identities and protocol were updated.
2. The actual hidden game renderer showed all 21 skills in both character creation and the gameplay skill list, with the existing ability and recipe details still working.

## 9. Expansion implementation verification

1. Implemented the approved initial roster, profession recipes, timed buffs, Sneaking and Athletics abilities, potion efficiency, gathering and resource regeneration, and tent rest. Shadowstep targets within four tiles.
2. The full solution test run passed 5,581 tests. Additional targeted runs verified dawn relocation and three-player TCP synchronization of the newly captured map data, buffs, stealth, and tent resting.
3. The real game was exercised with the hidden renderer through character creation and the gameplay Skills screen, including passive, active, and recipe unlock details.
4. Use [Skills.md](../Skills.md) as the maintained reference for the implemented skills and current balance values.
