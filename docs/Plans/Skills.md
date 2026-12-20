# Skills reference

Skills use base levels (0–100) for permanent progression and recipe requirements. Effective levels include equipment, buffs and passive-granted skill bonuses and determine ability availability and per-level benefits. Recipes learned from items remain known. Meat Stew and Beer require their recipe items. All skill thresholds are independently configurable.

| # | Skill | Training and purpose |
|---:|---|---|
| 1 | Red Magic | Red spells and relevant magical crafting. +1 red mana capacity and red spellpower per level. |
| 2 | Blue Magic | Blue spells and relevant magical crafting. +1 blue mana capacity and blue spellpower per level. |
| 3 | Green Magic | Green spells and relevant magical crafting. +1 green mana capacity and green spellpower per level. |
| 4 | Black Magic | Black spells and relevant magical crafting. +1 black mana capacity and black spellpower per level. |
| 5 | Swords | Sword strikes improve sword accuracy/critical chance and slightly improve sword crafting quality. |
| 6 | Axes | Axe strikes improve axe accuracy/critical chance and slightly improve axe crafting quality. |
| 7 | Blunt Weapons | Blunt weapon attacks improve their accuracy/critical chance and slightly improve crafting quality. |
| 8 | Daggers | Dagger attacks improve their accuracy/critical chance and slightly improve dagger crafting quality. |
| 9 | Bows | Bow shots improve bow accuracy/critical chance and slightly improve bow crafting quality. |
| 10 | Crossbows | Crossbow shots improve crossbow accuracy/critical chance and slightly improve crossbow crafting quality. |
| 11 | Dual Wielding | Attacks with a weapon in each hand train dual wielding. |
| 12 | Heavy Armor | Receiving or avoiding physical attacks while wearing heavy armor. Slightly improves crafting quality of heavy armor. |
| 13 | Light Armor | Receiving or avoiding physical attacks while wearing light armor. Slightly improves crafting quality of light armor. |
| 14 | Alchemy | Crafting potions (16 XP) and useful potion drinking (2 XP). +0.25% potion quality bonus per effective level. |
| 15 | Perception | First discoveries. Improves vision and detection of stealth and traps. |
| 16 | Trading | Buying and selling. +1 Bartering per effective level. |
| 17 | Sneaking | Unnoticed movement near enemies (2 XP per step) and theft. +1 Stealth, StealthDetection and Stealing, +2 BackstabPower per level. |
| 18 | Athletics | Every five normal steps (1 XP) and dodges (16 XP). +0.2% Dodge, +0.25% Digestion per level. |
| 19 | Smithing | Crafting weapons, armor and metallic goods (16 XP). +0.25% quality bonus per level; matching combat skill adds +0.05% per level. |
| 20 | Cooking | Crafting food and drinks (16 XP). +0.25% quality bonus per level. |
| 21 | Survival | Survival crafting (16 XP), wilderness walking (1 XP/5 steps), gathering (4 XP). +0.25% Digestion and +1% GatheringPower per level, plus +0.25% survival crafting quality per level. |

## Skill unlocks

| Skill | Level | Ability | Cooldown (rounds) | Effect |
|---|---:|---|---:|---|
| Red Magic | 1 | Spark | 0 | Magical damage |
| Red Magic | 10 | Red Mana Reserve | passive | +5 max red mana |
| Red Magic | 10 | Ice Bolt | 0 | Magic projectile, 6-tile range, 3 red mana, 30 base damage scaled by Intelligence and Red Magic |
| Red Magic | 15 | Arcane Affinity | passive | +2 effective Blue Magic |
| Blue Magic | 1 | Mystic Augment | 60 | Improve potion or wand quality |
| Blue Magic | 2 | Blue Mana Reserve | passive | +2 max blue mana |
| Green Magic | 1 | Berrycraft | 5 | Create a berry |
| Black Magic | 1 | Rotting Feast | 5 | Wither food to restore HP |
| Swords | 12 | Precise Slash | 5 | Sword strike with +10 accuracy |
| Alchemy | 25 | Efficient Potions | passive | +25% potion potency |
| Sneaking | 1 | Stealth | 5 after exit | Hide from observers until attacking or exiting. Observers detect individually. |
| Sneaking | 20 | Shadowstep | 15 | Move to the furthest legal adjacent tile of a target within 4 tiles and strike a hostile target with +20 accuracy and crit |
| Sneaking | 35 | Cloak of Shadows | 20 | Double dodge for 3 rounds |
| Athletics | 10 | Evasion | 10 | +20 + 0.5% per effective Athletics level dodge for 3 rounds |
| Athletics | 20 | Leap | 10 | Jump up to 4 tiles to a valid landing, crossing water and small obstacles |
| Athletics | 35 | Adrenaline Rush | 20 | +25% Resilience and critical chance for 4 rounds |

Red Magic's Apocalypse definition is a level-100 placeholder.

## Profession recipes and shared rules

1. Smithing unlocks bronze and iron ingots, short sword, simple dagger, hand axe and tools at level 0. Long Sword and Great Sword unlock at Smithing 15 and 25. Steel ingots require base Smithing 25.
2. Alchemy unlocks colored mana potions and Potion of Light Healing at 0. Light Healing uses an empty flask, aloe vera and water, with base healing 10 HP.
3. Cooking unlocks basic cooked meat and fish at 0.
4. Survival unlocks campfire, torch, water flask, arrows, bolts and rope (one cloth roll or two hemp) at 0, and a tent at 10. The general trader stocks hemp. One tent serves the whole party, with all members alive and present and enables free 4–24 hour rest, with full restoration after eight hours.
5. BackstabPower starts at 100%. An unaware target takes 200% normal melee attack damage or 150% normal ranged attack damage at baseline. Attacking ends stealth. Distraction reduces observer detection by 40 percentage points.
6. Digestion reduces food consumption proportionally, with complete starvation protection at 100%. Resilience mitigates damage except True damage.
7. Gathering depletion probability is base chance × 0.5^(GatheringPower / 100). Depleted nodes regenerate at new random valid sites at 06:00.
8. Buffs of different types stack. The same buff refreshes its duration. Buffs expire using world rounds, including during rest.

Detailed design and balance defaults are in [the skill expansion plan](Plans/SkillRoster.md).
