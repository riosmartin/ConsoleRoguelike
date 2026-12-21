# Equipment identities and progression

## 1. Design rules

1. Within each weapon category base damage increases in the existing item order. Lower-damage items receive stronger secondary bonuses, making their overall combat power comparable. High-damage items receive fewer or weaker bonuses. Use mostly positive modifiers, with negatives reserved for heavy handling or high raw damage/protection.
2. Balance one-handed and two-handed equipment by their slot costs and dual wielding's two strikes per action. Use the same ascending protection and decreasing bonus principle within each armor class/slot and across shields.
3. Material and fabric multipliers strictly increase and scale every positive and negative equipment modifier and applicable enchantment effect. Compare item identities at equal material, condition, quality and skill. Balance each higher tier to deliver greater overall power despite amplified drawbacks.
4. Profile numbers below are initial tuning proposals; mechanics and catalog sizes reflect the requested design.

## 2. Stats and combat mechanics

All chance bonuses in tables are percentage points (pp). Damage and physical resistance are raw constructor values. Existing crit multiplier is 150%.

| # | Mechanic | Rule |
|---|---|---|
| 1 | Accuracy and crit | Weapon-local modifiers add to existing MeleeHit/RangedHit and MeleeCrit/RangedCrit plus skill before clamping; crit damage adds to 150% (e.g. +30 gives 180%). |
| 2 | Negative dodge | Positive effective dodge is rolled normally. Negative effective dodge adds its absolute value to enemy attack accuracy, then treat dodge as zero. Example 65% accuracy versus -12 dodge = 77% accuracy. Apply existing DodgeMultiplier before this calculation. |
| 3 | Armor Penetration | New CharacterStat.ArmorPenetration, expressed in %. Add global stat and attacking weapon penetration, clamp 0–100%. Ignore that fraction of positive physical resistance before the existing damage formula. 100 resistance with 30% penetration becomes 70, dividing damage by 1.7. |
| 4 | Spellpower | Add generic Spellpower stat; effective color spellpower = its own stat + generic stat. Use effective value consistently in spells and UI. |
| 5 | Mana regen | Add ManaRegeneration and Red/Blue/Green/BlackManaRegeneration stats. Base rate is 100%; effective rate = max(0,100 + generic bonus + color bonus). At 100%, gain one mana every 40 turns; at 200%, one every 20 turns. |
| 6 | Parry | New wearer-wide Parry stat; roll for melee only after accuracy and dodge. See §3. |
| 7 | ShieldBlock | Activate existing stat for equipped shields. See §6. |
| 8 | Critical protection | Reduce only bonus critical damage. 40% protection turns a 150% crit into 130%. Proposed cap 60%. |
| 9 | Resistance to effects | Reuse BleedingResistance; add StunResistance, StaggerResistance and HamstringResistance. Scale proc chance by (1 - resistance/100), proposed equipment control resistance cap 75%. BleedingResistance reduces application chance; successful bleed stacks retain their fixed damage. Explicit creature immunity may prevent an effect. |

Attack order: accuracy (including negative dodge), positive dodge, melee parry, shield block, critical roll if unblocked, mitigated damage, eligible on-hit effects. Weapon accuracy, crit, crit damage, penetration and proc chances are local to that weapon's strike/shot. Dodge and parry apply to the wearer. Generic stats from armor, jewelry and enchantments apply to relevant attacks. Reuse shared calculations for prediction, including actual ranged impact distance.

Mana regeneration uses one persistent fractional accumulator per color, adding effective rate / 4000 mana per completed turn. Restore whole mana points up to maximum, discard excess progress when full, and preserve fractional progress through equipment changes and save/load. No regen if max mana is zero. Process once per completed turn including idle and skipped turns in both time modes. Sleeping regenerates mana as well. During World.Rest, advance each resting party member's accumulator in bulk using the elapsed rounds passed to World.AdvanceRounds, treating each as a regeneration turn. Do not double-credit normal turns. Off-map characters outside sleep retain progress until they take turns.

## 3. Buffs

| # | Effect | Rule |
|---|---|---|
| 1 | Bleeding | One stackable buff per victim. Each application adds one stack (4 damage per turn), refreshing duration to three victim turns. Example: three stacks deal 12 per turn for the next three turns. Stacks from all sources combine; no cap initially. Tick at end of the victim's turn, including stunned turns. Direct HP damage with normal death/events and retained source attribution. No recursive procs or XP from ticks. |
| 2 | Stun | Lose next turn. Nonstacking; repeat application while active does not extend it. No post-stun immunity initially. |
| 3 | Stagger | Cannot move or use active abilities; halve final attack accuracy (80% becomes 40%) for next turn. Basic attacks and waiting allowed. Ends at end of that turn. Nonstacking. |
| 4 | Parry | Chance to completely negate incoming melee attack, including damage and effects. Apply/refresh a nonstacking buff granting +15 pp accuracy and +15 pp crit chance until end of parrying character's next turn. Distinguish parry in results/events. |
| 5 | Hamstring | Prevent voluntary movement through end of victim's next turn; attacks, non-movement abilities and waiting allowed. Nonstacking. |

Effects run independently after positive damage from an eligible hit on a living target, excluding misses, dodges, blocks and parries. Status chance is conditional on a landed eligible hit. Apply victim-turn durations correctly regardless of turn ordering; if applied during the victim's turn, affect their next full turn. Stun, stagger and hamstring can coexist with dominant restrictions taking priority. Forced movement remains separate. Balance hard control and uncapped bleeding via proc chances, especially for dual wield and parties.

## 4. Weapon catalog

40 weapons total (35 existing ordinary weapons and five new staves replacing the three existing staves). Dashes mean no modifier; parry and dodge are equipped bonuses. Within each category the damage ladder rises, with declining overall secondary budgets within comparable hand-slot groups. The proposed damage gaps are narrower than the current ladder to make secondary benefits competitive at every material tier. Range is also part of the budget.

| # | Category | Bleed average | Parry average | Penetration average | Additional effects |
|---|---|---|---|---|---|
| 1 | Daggers | Highest | Moderate | Lowest | Precision, criticals, dodge |
| 2 | Swords | Moderate | Highest | Moderate | Defense |
| 3 | Axes | Moderate | — | Second highest with crossbows | Stagger |
| 4 | Blunt | — | — | Highest | Stun, stagger |
| 5 | Bows | Moderate | — | Moderate | Hamstring |
| 6 | Crossbows | High, below daggers | — | Second highest with axes | Reload |
| 7 | Staves | — | — | — | Color-specific or general spellpower and regeneration |

### 4.1 Daggers

| # | Item | Damage | Hit | Crit | Crit damage | Dodge | Pen. | Bleed | Parry | Role |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---|
| 1 | Stiletto | 20 | +16 | +12 | +25 | +5 | 5 | 45 | 6 | Precision assassin |
| 2 | Rondel | 22 | +12 | +6 | +15 | +3 | 18 | 42 | 5 | Finds armor gaps |
| 3 | Pugio | 24 | +12 | +8 | +10 | +4 | 6 | 35 | 4 | Reliable sidearm |
| 4 | Cinquedea | 26 | +4 | +3 | +5 | +2 | 4 | 45 | 2 | Wounding blade |
| 5 | MainGauche | 28 | — | — | — | +2 | 3 | 20 | 12 | Parrying specialist |

Averages: penetration 7.2%, bleed 37.4%, parry 5.8%.

### 4.2 Swords

| # | Item | Damage | Hit | Crit | Crit damage | Dodge | Pen. | Bleed | Parry | Role |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---|
| 6 | ShortSword (1H) | 30 | +15 | +8 | +15 | +6 | 20 | 22 | 16 | Agile duelist |
| 7 | Gladius (1H) | 32 | +12 | +6 | +10 | +3 | 28 | 18 | 12 | Thrusting precision |
| 8 | Scimitar (1H) | 34 | +8 | +4 | +10 | +4 | 15 | 30 | 10 | Bleeding cuts |
| 9 | BroadSword (1H) | 36 | +3 | +8 | +20 | — | 18 | 15 | 8 | Critical burst |
| 10 | LongSword (1H) | 38 | — | +2 | — | +2 | 16 | 12 | 12 | Defensive balance |
| 11 | GreatSword (2H) | 72 | +6 | +5 | +10 | +2 | 25 | 20 | 12 | Versatile two-hander |
| 12 | Claymore (2H) | 80 | -5 | +2 | — | — | 20 | 12 | 7 | Heavy damage |

Averages: penetration 20.3%, bleed 18.4%, parry 11%.

### 4.3 Axes

| # | Item | Damage | Hit | Crit | Crit damage | Dodge | Pen. | Bleed | Stagger | Role |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---|
| 13 | Tomahawk (1H) | 30 | +15 | +8 | +15 | +6 | 32 | 25 | 18 | Mobile axe |
| 14 | HandAxe (1H) | 33 | +12 | +6 | +10 | +3 | 38 | 20 | 16 | Reliable cutter |
| 15 | BeardedAxe (1H) | 36 | +7 | +4 | +5 | +2 | 42 | 15 | 18 | Armor disruption |
| 16 | Hatchet (1H) | 39 | +4 | +3 | +5 | — | 34 | 20 | 12 | Wounding chops |
| 17 | BattleAxe (1H) | 42 | -5 | +3 | +10 | — | 30 | 12 | 8 | Heavy damage |
| 18 | LochaberAxe (2H) | 78 | +5 | +4 | +10 | +2 | 36 | 18 | 24 | Crowd control |
| 19 | Labrys (2H) | 86 | -8 | +2 | — | — | 28 | 12 | 10 | Raw force |

Averages: penetration 34.3%, bleed 17.4%, stagger 15.1%. Preserve woodcutting.

### 4.4 Blunt weapons

| # | Item | Damage | Hit | Crit | Crit damage | Dodge | Pen. | Stun | Stagger | Role |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---|
| 20 | Mace (1H) | 36 | +12 | +6 | +10 | +3 | 50 | 10 | 30 | Reliable disruption |
| 21 | MorningStar (1H) | 39 | +8 | +5 | +10 | +2 | 45 | 15 | 20 | Stun specialist |
| 22 | SpikedMace (1H) | 42 | +5 | +4 | +5 | — | 52 | 8 | 15 | Armor crusher |
| 23 | WarHammer (1H) | 45 | -5 | +2 | +10 | — | 46 | 6 | 10 | Heavy force |
| 24 | GreatHammer (2H) | 86 | +3 | +4 | +10 | — | 55 | 15 | 20 | Heavy control |
| 25 | GreatFlail (2H) | 94 | -10 | — | +5 | -3 | 40 | 5 | 10 | Maximum damage |

Averages: penetration 48%, stun 9.8%, stagger 17.5%.

### 4.5 Bows

| # | Item | Damage | Range | Hit | Crit | Crit damage | Dodge | Pen. | Bleed | Hamstring | Role |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|
| 26 | ShortBow | 40 | 6 | +18 | +10 | +15 | +6 | 20 | 22 | 30 | Skirmisher |
| 27 | RecurveBow | 43 | 7 | +12 | +8 | +15 | +4 | 22 | 20 | 22 | Versatile hunter |
| 28 | LongBow | 46 | 8 | +8 | +5 | +10 | +2 | 25 | 18 | 14 | Precision |
| 29 | CrabBow | 49 | 9 | +3 | +3 | +5 | — | 18 | 12 | 20 | Pinning arrows |
| 30 | CompoundBow | 52 | 10 | -5 | +2 | — | — | 15 | 10 | 8 | Powerful shots |

Averages: penetration 20%, bleed 16.4%, hamstring 18.8%. All two-handed and use arrows.

### 4.6 Crossbows

| # | Item | Damage | Range | Hit | Crit | Crit damage | Dodge | Pen. | Bleed | Role |
|---|---|---:|---:|---:|---:|---:|---:|---:|---|
| 31 | HandCrossbow (1H) | 36 | 6 | +16 | +10 | +20 | +5 | 35 | 40 | Agile, shield-compatible |
| 32 | LightCrossbow | 74 | 8 | +12 | +8 | +20 | +3 | 38 | 35 | Precision |
| 33 | LeverCrossbow | 82 | 8 | +7 | +5 | +10 | +2 | 40 | 30 | Armor-focused |
| 34 | WindlassCrossbow | 90 | 9 | +3 | +3 | +5 | — | 32 | 25 | Long-range burst |
| 35 | Arbalest | 98 | 10 | -8 | — | — | — | 25 | 20 | Highest bolt damage |

Averages: penetration 34%, bleed 30%. Damage increases to compensate for mandatory reload, especially two-handed crossbows. Balance over firing and reloading turns.

1. Newly acquired crossbows start loaded, fire once, then unload even on a miss or terrain impact.
2. Press fire again while unloaded to submit a reload action. Reload consumes one turn, needs no target, fires no projectile and does not happen automatically by waiting. Next fire command enters normal targeting. Display readiness.
3. Loaded state belongs to the item, persists through swaps, transfers and save/load. Reload requires an available bolt but consumes none; firing consumes exactly one bolt as currently. Transferring an already used crossbow preserves its loaded state.
4. NPCs use the same reload action. Validate current equipped weapon/loaded state and ammo on server. Preserve existing projectile paths and interception. HandCrossbow remains one-handed.

### 4.7 Staves

Replace Quarterstaff, GnarledStaff and GreatStaff with five two-handed spellcasting focuses. Each has raw melee fallback damage 12. Four specialize in one magic color; the Prismatic Staff grants general spellpower at exactly half the color-specific value. Each staff provides a small matching mana regeneration bonus. Proposed raw values:

| # | Staff | Spellpower | Mana regeneration |
|---|---|---|---|
| 36 | RedStaff | +25 RedSpellpower | +10 pp RedManaRegeneration |
| 37 | BlueStaff | +25 BlueSpellpower | +10 pp BlueManaRegeneration |
| 38 | GreenStaff | +25 GreenSpellpower | +10 pp GreenManaRegeneration |
| 39 | BlackStaff | +25 BlackSpellpower | +10 pp BlackManaRegeneration |
| 40 | PrismaticStaff | +12.5 Spellpower | +5 pp ManaRegeneration |

Prismatic bonuses apply to every color through the generic stat rules. Apply the material multiplier to spellpower and regeneration; preserve the 50% spellpower ratio at each tier. Keep fractional spellpower until its final effect calculation.

Add WeaponStaff category, no dedicated staff skill for now. Basic melee can train BluntWeapons without blunt status effects; casting trains its own magic school. Material-bearing fittings allow material and enchantment progression. Remove old staves from generation/identities after save migration. Proposed legacy mapping: Quarterstaff → GreenStaff, GnarledStaff → BlueStaff, GreatStaff → RedStaff.

## 5. Armor catalog

Five slots, 12 types per slot, 60 total. Heavy and medium use metals; light and robes use fabrics. Each class has three types per slot. Retain the ten existing items. Heavy has highest physical resistance and negative dodge; medium balances protection and mobility; light emphasizes positive dodge, precision and stealth; robes give mana regeneration, spellpower, magical and phantasmal resistance with very low physical protection. Within each class/slot, increase physical protection and decrease the overall secondary benefit budget. Stat values below are raw values; regen and resistance-to-status bonuses are pp, spellpower and ordinary resistances are flat stat units.

### 5.1 Head

| # | Class | Item | Physical | Secondary profile |
|---|---|---|---:|---|
| 1 | Heavy | Open-Faced Helmet | 12 | +25% stun resistance, +6 detection, -2 dodge |
| 2 | Heavy | Helmet | 15 | +25% critical protection, +15% stun resistance, -3 dodge |
| 3 | Heavy | Great Helm | 18 | +8% critical protection, -5 dodge, -1 vision |
| 4 | Medium | Nasal Helm | 8 | +8 detection, +5 dodge, +12% stagger resistance |
| 5 | Medium | Spangenhelm | 10 | +12% critical protection, +10% stun resistance, +1 dodge |
| 6 | Medium | Chain Coif | 12 | +10% bleed resistance |
| 7 | Light | Hood | 4 | +8 stealth, +6 dodge, +4 detection |
| 8 | Light | Coif | 6 | +6 detection, +5 dodge, +4 magical resistance |
| 9 | Light | Padded Cap | 8 | +3 dodge, +8% stun resistance |
| 10 | Robe | Ritual Headband | 1 | +30 mana regen, +8 spellpower, +5 magical and +5 phantasmal resistance |
| 11 | Robe | Mystic Hood | 2 | +25 mana regen, +4 spellpower, +8 magical and +4 phantasmal resistance |
| 12 | Robe | Ritual Cowl | 3 | +15 mana regen, +3 spellpower, +4 magical and +6 phantasmal resistance |

### 5.2 Chest

| # | Class | Item | Physical | Secondary profile |
|---|---|---|---:|---|
| 13 | Heavy | Breastplate | 24 | +25% bleed resistance, +15% stagger resistance, -4 dodge |
| 14 | Heavy | Platemail | 30 | +20% critical protection, +12% bleed resistance, -6 dodge |
| 15 | Heavy | Full Plate | 36 | +8% bleed resistance, -10 dodge, -4 stealth |
| 16 | Medium | Scale Shirt | 16 | +5 dodge, +15% stagger resistance, +8% bleed resistance |
| 17 | Medium | Chainmail | 20 | +20% bleed resistance, +8% critical protection |
| 18 | Medium | Brigandine | 24 | +8% stagger resistance, -2 dodge |
| 19 | Light | Jacket | 8 | +9 dodge, +6 stealth, +6 magical resistance |
| 20 | Light | Vest | 12 | +6 dodge, +5 spellpower, +5 phantasmal resistance |
| 21 | Light | Gambeson | 16 | +10% bleed resistance, +2 dodge |
| 22 | Robe | Channeler's Robe | 2 | +60 mana regen, +10 spellpower, +12 magical and +12 phantasmal resistance |
| 23 | Robe | Wardweaver's Robe | 4 | +35 mana regen, +6 spellpower, +18 magical and +10 phantasmal resistance |
| 24 | Robe | Ritual Robe | 6 | +20 mana regen, +5 spellpower, +10 magical and +12 phantasmal resistance |

### 5.3 Hands

| # | Class | Item | Physical | Secondary profile |
|---|---|---|---:|---|
| 25 | Heavy | Mitten Gauntlets | 6 | +15% stagger resistance, +6 melee hit, -1 dodge |
| 26 | Heavy | Gauntlets | 8 | +10% stagger resistance, +4 melee hit, -2 dodge |
| 27 | Heavy | Plate Gauntlets | 10 | +4 melee hit, -3 dodge, -4 ranged hit |
| 28 | Medium | Mail Gloves | 4 | +5 melee hit, +4 ranged hit, +3 dodge |
| 29 | Medium | Scale Gloves | 6 | +4 melee crit, +8% bleed resistance |
| 30 | Medium | Riveted Gloves | 8 | +3 melee hit, -1 dodge |
| 31 | Light | Fingerless Gloves | 2 | +7 ranged hit, +6 melee crit, +3 dodge |
| 32 | Light | Gloves | 4 | +5 melee and ranged crit, +2 dodge |
| 33 | Light | Reinforced Gloves | 6 | +4 melee hit, +2 ranged hit |
| 34 | Robe | Silken Wraps | 0 | +30 mana regen, +8 spellpower, +4 magical and +4 phantasmal resistance |
| 35 | Robe | Channeling Gloves | 1 | +24 mana regen, +5 spellpower, +4 magical and +3 phantasmal resistance |
| 36 | Robe | Ritual Gloves | 2 | +14 mana regen, +3 spellpower, +3 magical and +3 phantasmal resistance |

### 5.4 Legs

| # | Class | Item | Physical | Secondary profile |
|---|---|---|---:|---|
| 37 | Heavy | Poleyns | 16 | +30% hamstring resistance, +12% stagger resistance, -2 dodge |
| 38 | Heavy | Legguards | 20 | +20% hamstring resistance, +15% bleed resistance, -4 dodge |
| 39 | Heavy | Plate Legguards | 24 | +10% hamstring resistance, -6 dodge |
| 40 | Medium | Mail Leggings | 10 | +5 dodge, +15% bleed resistance, +10% hamstring resistance |
| 41 | Medium | Scale Leggings | 13 | +3 dodge, +12% hamstring resistance |
| 42 | Medium | Splinted Leggings | 16 | +8% stagger resistance, -1 dodge |
| 43 | Light | Breeches | 6 | +8 dodge, +5 stealth |
| 44 | Light | Pants | 9 | +6 dodge, +5 phantasmal resistance |
| 45 | Light | Padded Leggings | 12 | +3 dodge, +8% bleed resistance |
| 46 | Robe | Mystic Trousers | 1 | +30 mana regen, +5 spellpower, +6 magical and +6 phantasmal resistance |
| 47 | Robe | Channeling Skirt | 2 | +22 mana regen, +4 spellpower, +8 magical and +4 phantasmal resistance |
| 48 | Robe | Ritual Legwraps | 3 | +15 mana regen, +2 spellpower, +4 magical and +5 phantasmal resistance |

### 5.5 Feet

| # | Class | Item | Physical | Secondary profile |
|---|---|---|---:|---|
| 49 | Heavy | Sabatons | 6 | +35% hamstring resistance, +8% stagger resistance, -1 dodge |
| 50 | Heavy | Greaves | 8 | +25% hamstring resistance, +5% bleed resistance, -3 dodge |
| 51 | Heavy | Plate Boots | 10 | +12% hamstring resistance, -5 dodge |
| 52 | Medium | Mail Boots | 4 | +5 dodge, +15% hamstring resistance |
| 53 | Medium | Scale Boots | 6 | +3 dodge, +10% stagger resistance |
| 54 | Medium | Splinted Boots | 8 | +8% hamstring resistance |
| 55 | Light | Soft Shoes | 2 | +10 dodge, +6 stealth |
| 56 | Light | Boots | 4 | +7 dodge, +4 stealth |
| 57 | Light | Reinforced Boots | 6 | +3 dodge, +10% hamstring resistance |
| 58 | Robe | Mystic Slippers | 0 | +25 mana regen, +5 dodge, +4 magical and +4 phantasmal resistance |
| 59 | Robe | Channeling Boots | 1 | +20 mana regen, +3 dodge, +5 magical and +3 phantasmal resistance |
| 60 | Robe | Ritual Shoes | 2 | +12 mana regen, +2 dodge, +3 magical and +4 phantasmal resistance |

### 5.6 Skills and armor integration

1. Add ItemCategory.ArmorMedium and ItemCategory.ArmorRobe, CharacterSkill.MediumArmor and CharacterSkill.Robes (23 skills total). Each robe piece occupies its corresponding existing body slot.
2. Register leveling handlers, skill initialization, identities/localized names, character creation and sheet, skill training. Extend SkillExperience defense XP per equipped piece and CraftAction skill mapping. No active/passive abilities until a later feature. Both skills grant leveling bonuses. Proposed initial per-level gains: medium armor +0.25 physical resistance and +0.10 dodge; robes +0.50 pp general mana regeneration and +0.20 each magical and phantasmal resistance. Apply reversible deltas when effective skill changes.
3. Medium implements MadeOfMaterial, robes implement MadeOfFabric. Reuse shared armor rules. Review class checks in enchantments (Archmage currently only light/heavy), NPC loadouts, crafting, item pools and UI. Keep enum values stable.

## 6. Shields

Four new off-hand metallic shields. Compatible with one-handed weapons including HandCrossbow. Two-handed equipment excludes shields through existing slot rules. Use existing defense skill progression; no separate Shields skill initially.

| # | Shield | Block chance | Absorption | Physical | Secondary profile |
|---|---|---:|---:|---:|---|
| 1 | Buckler | 45% | 40% | 2 | +8 dodge, +6 melee crit, +4 melee hit, -10 pp block against ranged |
| 2 | Round Shield | 40% | 55% | 4 | +4 dodge, +15% stun and stagger resistance |
| 3 | Kite Shield | 35% | 70% | 6 | +15 pp block against ranged, +8% critical protection, -3 dodge |
| 4 | Tower Shield | 30% | 85% | 10 | -8 dodge, -5 melee/ranged hit, -1 vision |

Absorption and physical resistance ascend, while block chance and additional bonuses decline. Evaluate mitigation and utility together.

1. After accuracy, dodge and melee parry, roll shield block against melee or ranged attacks. Combine shield base chance with wearer ShieldBlock once, cap at 60%. Magic bypasses block.
2. Successful block uses normal uncritical mitigated damage × (1 - absorption/100), rounded down. Partial damage still affects HP and can kill. Block prevents weapon status procs and on-hit effects. Full block uses existing Blocked result; represent partial block and absorbed damage explicitly in events and prediction.
3. Award defense XP once per attack. Guard bypass can remain a supported modifier for future use (proportionally reduce block chance). The current weapon profiles emphasize their requested penetration and category effects.
4. Material scales physical protection, block chance, absorption, all positive and negative secondary modifiers (including ranged block modifiers), and applicable enchantments. Clamp final block chance at its configured cap and absorption to 0–100%. Tune shield base values to preserve distinct roles after scaling.

## 7. Materials, fabrics and enchantments

Strictly increasing multipliers. Preserve existing first three values and extend progression with provisional higher tiers.

| # | Metal (ascending) | Multiplier |
|---|---|---:|
| 1 | Bronze | 0.75x |
| 2 | Iron | 1.00x |
| 3 | Steel | 1.50x |
| 4 | Hardsteel | 2.00x |
| 5 | Volcanite | 2.50x |

| # | Fabric (ascending) | Multiplier |
|---|---|---:|
| 1 | Cloth | 0.50x |
| 2 | Leather | 1.00x |
| 3 | Hardleather | 1.50x |
| 4 | Elegant Leather | 2.00x |
| 5 | Magic Leather | 2.50x |

1. Metals apply to weapons, staff fittings, medium/heavy armor, shields and jewelry. Fabrics apply to light and robe armor. Multiply base damage/protection and every intrinsic numeric bonus or penalty by the item's own multiplier. This includes positive and negative accuracy, crit chance, crit damage bonuses, dodge, parry, penetration, status proc chances and resistances, spellpower, mana regeneration, shield block and absorption. The universal 150% crit multiplier is a baseline; multiply the item's additive modifier only. Multiply individual equipment modifiers before combining wearer stats. For example Steel multiplies +8 dodge to +12 and -4 dodge to -6. Clamp final effective probabilities and percentages to applicable limits after scaling and combining. Fixed mechanics such as bleed's 4 damage per stack, status durations, reload action costs, item slots and base weapon range are not numeric equipment bonuses.
2. Scale enchantment power exactly once with the item's material/fabric multiplier; material-less items use 1.0x. Scale flat stats, damage and numeric chance bonuses where applicable; fixed categorical mechanics and economic multipliers remain as configured. Keep fractions until the final integer calculation.
3. Examples from current enchantments: Arcanist's +7 magical on-hit damage is 10.5 on steel and 17.5 on Volcanite, before integer conversion. Archmage's +15 spellpower per color becomes +37.5 on Magic Leather. Warding's +10 magical/phantasmal resistance becomes +20 each on Hardsteel. Scouting's +1 vision is multiplied, with whole-tile range at calculation. Gilded is a price modifier, so retains its configured factor.
4. Condition and quality still scale existing primary base values as before. Enchantment power uses the material/fabric multiplier only. Persist base/unscaled enchantment data or deterministic scaled effects, avoiding double multiplication during restore, equip, reapplication.
5. Extend Material/Fabric enums preserving existing serialized numeric IDs. Add identities, translations/name grammar, item generation and progressively rarer acquisition/price. Existing material gathering bonuses remain monotonic. Add recipes and required ingredient items for Hardsteel, Volcanite, Elegant Leather and Magic Leather, extending existing crafting/smelting infrastructure and fabric-processing recipes as needed. Add recipe identities, localization and discovery/acquisition. Supply ingredients through trader stock and appropriate loot so recipes are usable. Resource gathering nodes for the new tiers are deferred.
6. Check final integer primary values and positive bonuses remain nondecreasing and negative penalties scale in magnitude for higher tiers. Small values may round to the same integer and probability caps may flatten progression. Retune raw values so higher materials improve overall power while amplifying each item's advantages and disadvantages.

## 8. Other equipment

| # | Equipment | Proposed role |
|---|---|---|
| 1 | Ring | Offensive attunement: base resistance 8 and +6 spellpower in two colors based on its existing random magical/phantasmal resistance (magical red/blue, phantasmal black/green). Two finger slots. |
| 2 | Necklace | Protective ward: base resistance 22 of selected type and +10% critical protection. |
| 3 | Torch | Preserve off-hand light, vision and crafting source; competes for off-hand slot. |
| 4 | SparkWand / InertWand | Retain finite-use ranged magic, cooldown, condition consumption (10/use) and spent crafting substrate. |
| 5 | Arrow / Bolt | Standard ammunition; weapon profiles supply intrinsic effects. |
| 6 | Pickaxe / FishingRod | Retain gathering roles and support higher metal tiers. |
| 7 | Other crafting and consumable items | Retain existing functional identities. |

## 9. Implementation phases

| # | Phase | Work |
|---|---|---|
| 1 | Shared rules | Add stats, signed dodge, variable critical damage, penetration, generic spellpower and mana-regen accumulation. Use shared attack resolution/prediction. |
| 2 | Buffs and reactions | Implement five effects, victim-turn lifetime, restrictions, defense events and shared on-hit processing. |
| 3 | Weapons | Apply 35 ordinary profiles, replace old staves with four color staves and a Prismatic Staff, add reload action, NPC use and loaded state. |
| 4 | Armor and skills | Add medium/robe armor types, categories and skills. Add 30 medium/robe types and 20 more heavy/light types; rebalance all 60. |
| 5 | Shields | Implement four off-hand shields, shared block rules, partial results, skill XP and UI. |
| 6 | Material progression | Add metal/fabric tiers, recipes and ingredient acquisition, all signed modifier and enchantment scaling, rarity and price updates. Resource nodes are deferred. |
| 7 | Presentation and state | Complete item descriptions, localization, targeting preview, new stats, status displays, events and state capture/save migration. |
| 8 | Validation and tuning | Compare all profiles in common matchups and party combat; verify multiplayer, gear generation, skills and progression. |

### 9.1 Integration details

1. GameRules owns generic rules; Demo owns concrete content; Application owns identities, descriptors, event presenters and localized text. Follow CLAUDE.md, docs/Localization/Guide.md, Glossary.md and update docs/Architecture.md during implementation.
2. BaseMeleeWeapon/BaseRangedWeapon supply Attack objects; extend immutable attack-local profiles and AttackResolution/Predict. Existing weapon OnHitEffects and BaseEquipment.CharacterMutators are mutable lists captured in state. Keep intrinsic profiles separate or version-migrate their lists. Existing stat totals include applied equipment; prevent duplicate mutation on restore.
3. BaseRangedWeapon persists raw damage/range. Migrate legacy raw values to new type profiles while retaining legitimate item mutations. Old staff names need mapping at restore; default legacy crossbows to loaded. Add new stats/skills to old dictionaries, update save/protocol compatibility and state hashes. Preserve rolled jewelry resistance.
4. World.Buffs currently expires buffs by CurrentRound. Add victim-turn processing via engine/character lifecycle, including both time modes. Stun auto-skips before an action can be chosen, stagger blocks active abilities and movement, hamstring blocks voluntary movement. Validate through normal action paths for players/NPCs; stale screens should receive normal validation feedback. Ordinary inventory/item use remains available under stagger in the proposed interpretation.
5. Persist mana fractional progress (including bulk sleep regeneration), bleed stack/source/duration, control buff duration, parry buff and reload state. HP changes use standard death/events. All server-authoritative outcomes and client previews must agree; no independent client RNG/timers.
6. Extend ItemPool, blueprints, recipe eligibility, trader/loot generation and starter options. Reflection discovers concrete types, so audit distribution to avoid rare materials or class-specific gear flooding low-level loot. Update item stacking where loaded state changes equivalence.
7. Add identities for new equipment, materials/fabrics, stats, effects, categories and skills, and all localized descriptions/names in every supported language. Show intrinsic and scaled numeric properties in all item details, block/parry/crit predictions, readiness, visible status duration and mana rate.

## 10. Acceptance and balance

1. Check exactly 40 weapons (35 ordinary, four color staves and one prismatic staff), 60 armor pieces (12 per slot, three per class), four shields, five metals/fabrics, 23 skills. Verify each is generated, displayed, equipped, saved and restored.
2. Test increasing damage order within every ordinary weapon category, increasing armor protection within each class/slot, ascending base shield absorption, and increasing material multipliers. Verify positive and negative intrinsic modifiers and enchantments scale exactly once; check final caps and prismatic staff's 50% spellpower ratio. Compare same material/quality/condition with fewer secondary benefits on higher raw power items.
3. Simulate at least six turns per scenario including neutral, fast/dodging, armored, shielded, bleed-immune, caster and cooperative encounters. Measure damage per action, control, avoidance, damage received, range, mana recovery and slot costs. Count reload turns and dual wield strikes. Each profile needs a preferred practical scenario and comparable overall power. Adjust values that cause strict dominance, maintaining the user's specified damage order and proc category rankings.
4. Verify penetration and proc category averages, realized effects after hit/defense, negative dodge, crit damage, shields and parry reaction timing, uncapped bleed stacks, stun/stagger/hamstring restrictions and 100/150/200% mana regen, including bulk sleep regeneration without duplicated progress. Evaluate party focus fire and repeat control. Change the effect rules only if the user approves.
5. Test material/enchantment combos, equipment swap/transfer, load/save, crafting recipe/ingredient availability, NPC AI, targeting and multiplayer state. Verify crossbows start loaded and consume ammunition only on firing; test Medium Armor and Robes stat gains and losses. Run dotnet test src/ConsoleRoguelike.sln and real-game/UI checks according to CLAUDE.md.
6. Defer new ammunition families, throwing, multi-tile reach, cleave and armor active/passive abilities until after base equipment balance.

## 11. Confirmed design decisions and implementation defaults

1. Material multipliers scale all numeric equipment bonuses and penalties and applicable enchantments.
2. Add recipes for all four new material/fabric tiers. Resource nodes are deferred.
3. Newly acquired crossbows start loaded. Reload costs a turn; ammo is consumed on firing.
4. Mana regenerates during sleep and ordinary completed turns.
5. BleedingResistance reduces application chance. Applied stacks deal 4 HP damage per turn each for three turns, refreshing duration on reapplication.
6. Medium Armor and Robes grant leveling stat bonuses; abilities follow later.
7. Four colored staves grant specific color spellpower and regeneration. The Prismatic Staff grants general spellpower equal to 50% of a colored staff and a small general regeneration bonus.
8. The armor requirements are complete.

Remaining numerical details, including exact skill stat gains, raw profiles, recipe costs, caps and drop weights, are tunable implementation defaults. No outstanding design clarification is required to begin. Stun remains nonstacking with no additional immunity, and bleed stacks are uncapped under the stated mechanics.

This is the completed design plan for the implementation turn. Numeric profiles are tuning proposals.


## Initial implementation balance check

A six-turn expected-value comparison used ordinary hit/crit probabilities, physical resistance, dodge, bleed stack/refresh probabilities and estimated damage avoided by dodge/parry. It sampled skills 0, 25 and 75, physical resistance up to 400, target dodge up to 50%, melee and ranged distances, bleed immunity, and varying incoming damage and control utility. The ranged comparison included the crossbow reload turns. Each ordinary weapon had at least one preferred scenario in this initial model after increasing Rondel penetration to 18% and bleeding chance to 42%. This was an analytical screening of the proposed profiles; live cooperative encounter testing and numerical tuning remain necessary to establish equal overall power across actual builds.
