# Plan – Creatures, factions and AI

**Status: finished.** All the phases in [§9](#9-implementation-phases) are done. The known limitations, accepted or left for later, are in [§8](#8-shortcomings-and-risks).

Paths are relative to `src/`. See [Architecture.md](../../Architecture.md) for the existing systems.

## 1. Summary

| Feature | Approach | Lives in |
|---|---|---|
| Factions | An enum. Each character has a set of them. | GameRules `Characters/Factions/` |
| Hostility | Each character remembers who attacked it, whatever their factions. Attacking a citizen also sets the `Citizen` faction against the `Player` faction for good, and the guards enforce it. | GameRules `BaseCharacter` and `World` |
| AI | Small reusable behaviours (attack, flee, roam, wander). Each NPC is a prioritised list of them. | Demo `Characters/AI/` |
| NPCs | `Wolf` (finished), `Bunny`, `GiantRat`, `Guard` (new), `Bandit` (moved to the new AI) | Demo `Characters/` |
| Population | A `MapPopulator` fills each map after the world is generated. | Demo `Worlds/` |
| Presentation | Identities for NPCs and factions, better combat messages, a way to attack peaceful characters | Application |

No new packages are needed.

I tried the riskiest parts (chasing, fleeing, roaming) in a throwaway prototype running on the real engine and map generators. The figures marked *measured* come from it.

## 2. Decisions

### Agreed

| # | Topic | Decision |
|---|---|---|
| D1 | Bandits in Lindernix | None. It's fine that guards have nobody to fight yet. |
| D2 | Attacking a guard or any other `Citizen` | New `Player` faction. When the player attacks a `Citizen`, all the guards become hostile to the `Player` faction, permanently. |
| D3 | Walking into a character who shares a faction with the player | The movement is rejected, or their conversation opens if they have one (the Blacksmith and the guards). Attacking has to be explicit, with a new key (`F`). Once the character is hostile to the player, walking into it attacks. |
| D4 | Food | Only player characters consume food and starve. Starving just takes HP away, it isn't an attack. |
| D5 | Bunny speed | 75 SP: 3 steps per turn. |
| D6 | How long hostility lasts | Between characters, until the player leaves the map. Between factions, forever. |
| D7 | Respawning | NPCs don't respawn. |
| D8 | Animal glyphs | Letters for now: `w`, `b`, `r`. |
| D9 | Giant rats | Neither `Prey` nor `Hunter`. |
| D10 | Castle | 10 guards. |
| D11 | `Blacksmith` and `Citizen` | Both join the `Citizen` faction. The Blacksmith hits back without leaving his place. Citizens run away (none is placed on a map yet). |
| D12 | NPC stats | The ones in §5, to be adjusted later. |
| D13 | Starting equipment | The hero starts with its short sword equipped. |

Also agreed:

- **Distances** are straight-line distances (`PointExtensions.Distance`), and "5 tiles" includes exactly 5.
- **Everything needs line of sight.** "In sight" is the character's vision range, 6 by default.
- **An NPC that already has a target keeps following it.** It only switches when someone else attacks it, and then its target is the attacker. A wolf chasing a bunny ignores everyone else until then.
- **Bunnies don't run from other `Prey`**, only from everyone else.
- **Bandits** are only `Criminal`, so wolves attack them and they fight back. They attack any `Citizen` who isn't also `Criminal`, which includes the player.
- **Populations are per map.**

### How I apply D2 and D6

There are two kinds of hostility:

| | Personal | Faction |
|---|---|---|
| Starts when | A character is attacked by another | The player attacks a `Citizen`, even if it dies at once |
| Who reacts | Only the victim | Every guard, in Lindernix and in the castle, whether it saw the attack or not |
| Ends when | The player leaves the map | Never, until a new game |
| Example | A wolf fighting the player | The city against the player |

- Hostile guards still have to **see** the player to attack.
- **Only guards** react for others. The Blacksmith keeps talking and trading with the player unless he is attacked himself. Then he does neither, and his weapon racks are closed too, until the player leaves the map.
- Only attacks **by the player** start a faction hostility. A wolf that bites a guard becomes the enemy of that guard alone.
- When the player leaves a map, its characters also stop chasing the player. If it comes back, they have to notice it again. An NPC chasing another NPC keeps its target.
- Teleporting within the same map doesn't count as leaving.
- Self-inflicted attacks change no hostility for anyone.

## 3. Factions and hostility (GameRules)

### Factions

```csharp
public enum CharacterFaction { Player, Wilderness, Criminal, Citizen, Hunter, Prey }
```

`Character` gets `Factions`, `AddFaction`, `RemoveFaction` and `HasFaction`. Each NPC adds its own in its constructor, and `Hero` adds `Player` and `Citizen`. A Forest Robber would simply add both `Wilderness` and `Criminal`. The constructors of the base classes don't change, so existing characters and test doubles keep compiling.

| Character | Factions |
|---|---|
| Hero | `Player`, `Citizen` |
| Guard, Blacksmith, Citizen | `Citizen` |
| Bandit | `Criminal` |
| Wolf | `Wilderness`, `Hunter` |
| Bunny | `Wilderness`, `Prey` |
| Giant Rat | `Wilderness` |

There is no fixed table of faction relations. Who attacks whom by nature depends on the NPC and the distance (a wolf at 5 tiles, a rat at 2), so it belongs to each NPC's AI (§4).

### Hostility

**Personal.** `BaseCharacter` keeps the characters it is hostile to. It also keeps its last attacker, which its AI needs to switch targets (§4).

**Faction.** `World` keeps which factions are hostile to which (`SetFactionHostility`, `IsFactionHostileTo`). It belongs to the world and not to each guard because it has to reach the guards of other maps and last the whole game. A new game creates a new `World`, so it starts clean.

`Character.IsHostileTo(character, world)` is the single question that the AI and the screens ask. By default it checks the personal hostility. `Guard` also checks whether the `Citizen` faction is hostile to any faction of that character.

Both start in `BaseCharacter.ReceiveAttack`, the single point every attack goes through: melee, Spark, wands, on-hit effects and, later, throwing.

1. If the attacker is the victim itself, the damage applies but no hostility starts. The player can cast Spark on its own tile and is a `Citizen`, so otherwise it would set the city against itself.
2. If the victim survives, it becomes hostile to the attacker (`CharacterBecameHostileEvent`, only the first time).
3. If the attacker is a `Player` and the victim a `Citizen`, the `Citizen` faction becomes hostile to the `Player` faction (`FactionBecameHostileEvent`, only the first time).

When the player leaves a map, `World.ChangeMap` calls `OnPlayerLeftMap()` on every character of that map. It clears its personal hostility and last attacker, and its AI drops the player if it was its target. Faction hostility isn't touched.

Stealing, or attacking a weapon rack, doesn't cause hostility for now.

### Other rule changes

| Change | Why |
|---|---|
| `Character.GetWalkCost()`, 50 by default, used by `WalkAction` instead of its constant | The bunny returns 25. It follows `GetMeleeAttacksCost()`. |
| `World.GetVisibleCharacters(character)` | `World.CanSee` recomputes the field of view on every call. The AI needs it once per decision, not once per candidate. |
| Food consumption moves from `BaseCharacter` to `PlayerCharacter`, and starving takes 1 HP directly instead of creating an `Attack` with the player as its own attacker. At 0 HP it dies as usual. | D4. The character panel also hides the food bar of NPCs, which would always be full. |

## 4. AI (Demo)

### Structure

```csharp
public interface AIBehavior
{
    /// Null when the behaviour has nothing to do now, so the next one is asked.
    CharacterAction GetAction(Character performer, World world);
    void OnPlayerLeftMap();
}
```

`CharacterAI` holds an ordered list of behaviours and returns the first action it gets, or a `PassAction`. NPCs own a `CharacterAI` and call it from `GetAction`. `BaseNpc` does it for the humanoids, and `BaseAnimal` for the animals. It is a component and not a base class because animals extend `Creature` while bandits and guards extend `BaseHumanoid`.

| NPC | Behaviours, in order | Attacks on sight | Within |
|---|---|---|---|
| Wolf | attack, roam | `Prey` | sight |
| | | anyone not `Wilderness` | 5 |
| Bandit | attack, roam | `Citizen` and not `Criminal` | sight |
| Guard | attack, roam | `Criminal` | sight |
| Giant Rat | attack, wander | anyone not `Wilderness` | 2 |
| Bunny | flee (anyone not `Prey`, within 5), wander | – | – |
| Blacksmith | attack without moving | – | – |
| Citizen | flee (hostile characters only) | – | – |

### The behaviours

**`AttackBehavior(targetDetector, canMove)`**. A `CharacterDetector` holds the target rules, each with a condition plus an optional distance. Characters it is hostile to are always valid targets while in sight, so self-defence needs no rule.

1. **Attacked by someone else since its last action?** The attacker becomes its target. With several attackers, the latest one counts.
2. **Already has a target?** It keeps it, even if another one comes closer or the target goes beyond the distance at which it was noticed.
3. **No target?** It chooses the nearest visible valid one it can reach.
4. If the target is adjacent, it attacks. Otherwise, it walks towards it.
5. If the target is out of sight, it goes to where it last saw it. If it isn't in sight from there, it gives up. This makes hiding possible.

The target is dropped when it dies, or when it stops being valid: a bandit forgets a wolf that attacked it once the hostility is cleared. If the way is blocked, for example by another wolf in a tunnel, it waits, and after 3 actions without a path it chooses again.

**`FleeBehavior(threatDetector)`**. Looks at every tile reachable in 8 steps and heads for the one with the longest walking distance to the nearest threat. Comparing only the 4 neighbouring tiles is simpler, but runs into dead ends. If there is nowhere better to go, it stays.

> The character's own tile must not count as occupied when measuring those distances. In my first prototype it did, so standing still looked like the safest choice and the bunny never moved.

**`RoamBehavior(random)`**. Picks a random reachable tile 8–15 steps away (or nearer, if it is closed in a small area), walks there, then picks another. If something blocks the way, it picks a new one. It never chooses a transition tile, so a guard doesn't stop in the castle entrance, nor a door.

**`WanderBehavior(random, stepChance)`**. Stays still most turns, and sometimes takes one random step.

These two receive their `Random` in the constructor, like the map generators, so tests can fix the seed.

### Pathfinding limits

`TileMap.FindPath` gives up after searching 2000 tiles, even if a path exists. That is why roaming uses short trips. In the end, roaming and fleeing don't use it: they measure the walking distance to the tiles around, so every destination they choose can be reached. Only chasing does. *Measured* with 25 characters on each map:

| Trip | Lindernix | Forest | Cavern | Time per search |
|---|---|---|---|---|
| 1–7 tiles, margin 8 | 94% found | 98% | 99% | 0.05–0.13 ms |
| 8–15 tiles, margin 8 | 86% | 97% | 85% | 0.1–0.2 ms |
| 40–130 tiles, whole map | 69% | 100% | 86% | 1.3–3 ms |

In the castle, 80% of the 8–15 tile trips are found, in 0.1 ms. A failed roam just picks another destination. Chasing uses a margin of 8 instead of the 3 the bandit had, to get around larger obstacles.

A full round with 5 wolves and 5 bunnies took about 1.5 ms on average and 21 ms at worst, so the game won't feel slower.

### What happens to `Bandit`

Its previous AI was replaced. This also fixed two problems noted in the previous plan: it kept a stale position of the player after a map change, and it noticed targets at 7 tiles, farther than it can see.

## 5. NPCs (Demo)

A new abstract `BaseAnimal : Creature` holds what the three animals share (melee damage and cost, meat dropped), so each one only passes its numbers, like the items do.

| NPC | HP | SP | Steps per turn | Attack | Drops |
|---|---|---|---|---|---|
| Wolf | 40 | 100 | 2 | 10 damage, 75 SP | 3–5 raw meat (as today) |
| Giant Rat | 20 | 60 | about 1 | 5 damage, 50 SP | 0–1 raw meat |
| Bunny | 10 | 75 | 3 | none | 1 raw meat |
| Bandit | 100 | 60 | about 1 | random melee weapon (as today) | its inventory |
| Guard | 120 | 80 | 1–2 | iron long sword | its inventory |

For reference, the hero has 100 HP and takes 2 steps per turn.

- **Wolf.** The unfinished class had 15 damage. That is 20 HP per turn against an unarmoured hero, so a pair of wolves would kill in 3 turns. It goes down to 10. Its constructor is now `(Guid id)`, the one `CreatureBlueprint` uses.
- **Guard.** An iron long sword does roughly 60–80 damage per hit, so it kills a bandit, or an unarmoured hero, in about 2 turns. It gets a `GuardBlueprint` with heavy armour, found automatically like the others, and is added to the choices in the Ogmo project so it can be placed by hand.
- **Names.** Guards and bandits get a random first name from `RandomNameGeneratorLibrary`, which Demo already referenced but didn't use. Animals have no name, only their identity.

**NPCs must not be given weapon skills for now** (see §8, attack speed).

## 6. Populating the maps (Demo)

| Map | NPCs |
|---|---|
| Lindernix | 10 guards |
| Each forest | 4–6 wolves, 4–6 bunnies, 1–2 bandits |
| Each cavern | 7–12 giant rats, 2–3 wolves |
| Castle | 10 guards |

That is about 210 NPCs in total, but only the ones on the current map play turns: 10–15 at a time.

`MapPopulator` runs in `WorldGenerator`, once the maps are connected. `OverworldGenerator` exposes the forests and caverns it creates, and keeps knowing nothing about characters. The castle is already created by `WorldGenerator`. Each NPC is placed on a random tile that is:

- walkable, free and not a transition;
- connected with the rest of the map. Lindernix has two closed pockets, of 24 and 7 tiles, where a guard would be trapped;
- at least 10 tiles from where the player can arrive: transitions, connected borders and the starting position;
- for bunnies, at least 12 tiles from any wolf.

## 7. Presentation (Application)

### Identities

| File | New entries |
|---|---|
| `TileInhabitants.json` | `Guard`: glyph 288 (man), colour 80, 220, 255 |
| | `Bunny`: glyph 98 `b`, colour 235, 225, 205 |
| | `GiantRat`: "Giant Rat", glyph 114 `r`, colour 150, 105, 70 |
| | `Wolf`: changes from glyph 64 `@` to 119 `w`, same grey |
| `Factions.json` (new) | Name and colour of each faction, with a `FactionIdentityProvider` that checks none is missing, like the skills one |

### Screens and messages

- **Character panel.** Shows the factions of the selected character, one per line, and "Hostile" if it is hostile to the player. This is visible with the existing look mode (`L`).
- **Log.** Messages used to mix class names and character names: "You attacked GiantRat", or "Character  Attacked you" for an animal without a name. Attack, Spark and death messages now use the identity's name plus the character's name, if it has one. Spark and the on-hit effects are also reported before their consequences, like melee attacks already were.
- **New hostility**, when the player causes it: "The guards are now hostile to you!" for the faction, and "X is now hostile to you!" for a single character. If the victim is a guard, only the first one is shown.
- **Fights between NPCs** keep today's behaviour: the hit flash and the death message, only when in sight. Logging every hit would fill the 6 lines of the log.
- **`WalkCommand`**, when the player walks into a character:

| Character | Result |
|---|---|
| Hostile to the player, whatever its faction | Attack |
| Has a conversation (Blacksmith, guards) | Opens the dialog |
| Shares a faction with the player, without a conversation | Movement rejected, and the log says "X is in your way" |
| Anyone else (bandits, animals) | Attack |

- **Weapon racks** open the shop, unless their owner is hostile to the player. Then the log says "X doesn't want to trade with you".
- **Guard conversation.** Every guard says "I'm a guard defending the city from criminals!", and the only choice is "[Leave]".
- **`AttackState`** (key `F`), modelled on `StealingState`: the player selects an adjacent target to attack, whatever its faction. It is only needed to start a fight with a peaceful character. It also makes it possible to attack the Blacksmith, who couldn't be attacked in melee before.

### Starting equipment

`WorldGenerator` equips the starting short sword in the main hand. It is the one prepared with bonuses and an enchantment, so the hero starts with their effects: vision 7 instead of 6, 99 SP instead of 100, and about 15–25 damage per hit plus 5 magical, instead of 1.

## 8. Shortcomings and risks

| Issue | Consequence | Proposal |
|---|---|---|
| **NPCs don't change maps** | Stepping over a border always escapes a chase. | Accept. Fixing it means simulating several maps, which would be a separate plan. |
| **There is no way to make peace with the city** | After attacking one citizen, Lindernix, the centre of the world, is dangerous for the rest of the game: a guard kills in about 2 turns. | Intended. It can only start on purpose (`F`, Spark or a wand). A fine or a pardon could be added later. |
| **Chasing NPCs can be distracted** | A wolf following a bunny ignores a player next to it until attacked. | Intended, by the rule of keeping the target. |
| **Attack speed formula** (existing defect) | `GetMeleeSpCost` expects an attack speed around 100, but it starts at 0. With no skill, it is ignored. With a weapon skill of 10, a 70 SP sword costs **700 SP**. This also affects the player: the starting short sword gives +2 to blunt weapons, so with it equipped from the start, adding a mace in the other hand makes each attack cost about 3300 SP. | Ignored for now, as only the sword will be used. NPCs get no weapon skills. |
| **Little healing** | HP doesn't regenerate, and only Rotting Feast restores it. A single forest or cavern is fine, but the damage adds up over several (§9). | Left for later: healing spells will be added in the future. |
| **Every attack hits** | Hit, dodge and critical chances aren't rolled yet, so fights depend only on damage and numbers. | Out of scope. Balance will need another pass when they are added. |
| **Prey runs out** | *Measured*: with 5 wolves that keep their targets and 5 bunnies, about 4 bunnies are alive after 200 rounds and 3 after 500. Time only passes while the player is on the map. | Accept (D7). |
| **Bunnies are very hard to catch** | *Measured*: a lone wolf caught a bunny in 5% of 60-round chases. A player will need Spark or a corner. | Intended, I think. Lower its SP if it is frustrating. |
| **NPCs can block narrow passages** | A guard in a doorway or in a 1-tile hallway of the castle stops the player, who can't push or swap places. | Accept. Roaming guards move on by themselves. *Measured*: with 10 of them in 20 castles, none stayed still for more than 2 rounds. A player standing in their way wasn't simulated. |
| **Enemies queue in narrow tunnels** | Occupied tiles block pathfinding, so a wolf behind another one finds no path. | It waits, then chooses a target again. Acceptable in tunnels 2–3 tiles wide. |
| **Movement isn't animated** | The map is redrawn once all the turns are presented, so a bunny jumps 3 tiles at once. | Accept for now. |

## 9. Implementation phases

Each phase leaves the game playable, includes its tests, and updates `Architecture.md` and `Testing.md`. NPCs are only placed on the maps in the last one, when everything they need exists.

| # | Phase | Main tests | Status |
|---|---|---|---|
| 1 | Factions and hostility, their identities and the character panel | Several factions at once. Hostility from melee, Spark and on-hit effects, to a character and to a faction, and not from attacking oneself. Leaving the map clears the personal one but not the faction one, and a teleport clears neither. Every faction has an identity. | Finished |
| 2 | Walking cost, visible characters, food | A cheaper walk gives more steps per turn. Walls and range hide characters. Only the player consumes food. Starving takes HP, can kill, and isn't an attack. | Finished |
| 3 | AI behaviours, and `Bandit` moved to them | Each behaviour alone with a fixed seed: nearest target, keeping it when another comes closer, switching when attacked, losing sight, last known position, dead ends, blocked paths. A bandit ignores wolves until attacked. | Finished |
| 4 | `Wolf`, `Bunny`, `GiantRat`, their identities and the log messages | The exact distances (5 and 6, 2 and 3). A wolf hunts bunnies and ignores rats. A bunny takes 3 steps and escapes. Meat dropped. | Finished |
| 5 | `Guard` and its blueprint, reactions of `Blacksmith` and `Citizen` | A guard attacks bandits and ignores the player. Attacking or killing any citizen turns every guard, castle included, and they are still hostile after leaving and coming back. A wolf attacking a guard doesn't. The Blacksmith fights back without moving. | Finished |
| 6 | Player interaction: walking into characters, attack key, starting sword | Walking into each kind of character, hostile or not. Attacking a guard and the Blacksmith with `F`. The hero starts with the sword and its bonuses. | Finished |
| 7 | `MapPopulator`, then a balance check | Over many seeds: the number of each NPC per map, valid and reachable positions, minimum distances. Hundreds of rounds on every kind of map with no invalid NPC actions. | Finished |

### Balance check

The stats stay as they are. They will be adjusted in a later playtest.

*Measured* with the final NPCs and the hero's starting equipment, always starting at full health. The hero attacks whoever is next to it and never uses magic, potions or armour.

| Fight in the open (100 each) | Hero wins | HP lost when winning |
|---|---|---|
| 1 wolf | 100% | 0 |
| 2 wolves | 100% | 10 |
| 3 wolves | 100% | 40 |
| 1–3 giant rats | 100% | 0 |
| 1 bandit | 90% | 41 |

| Trip (60 each) | Survives | HP left | Attackers met |
|---|---|---|---|
| Crossing a forest from side to side | 93% | 86 | 0.7 |
| Walking to the end of a cavern | 100% | 69 | 3.5 |

A single trip is quite safe, and bandits are the most dangerous enemy. The risk is in chaining several trips, as HP doesn't come back by itself. Giant rats are almost harmless: the sword kills them in 1 or 2 hits. Generating the whole world takes about 0.3 seconds.

**Existing tests that changed on purpose:**

- `BanditTests` and `BanditTurnsTests`: a bandit without a target roams instead of passing, its range is its sight, and it takes the nearest target instead of preferring the player.
- `CommandsTests`: walking into a `Citizen` no longer attacks it.
- `WorldGeneratorTests`: the generated maps are no longer empty.
- The food tests in `BaseCharacterTests`, `GameEngineTests` and `GameEngineTurnOrderTests`: they used creatures, and now use a player character.
- `Wolf` leaves the list of code excluded from testing (`Architecture.md` §10 and `coverlet.runsettings`).
