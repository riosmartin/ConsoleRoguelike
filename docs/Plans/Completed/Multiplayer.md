# Plan – Multiplayer over the network

**Status: finished.** Every phase is implemented, reviewed and tested; the result is described in [Architecture.md](../../Architecture.md) (§6, §11, §12, §13). Every decision is in [§11](#11-decisions). Progress is in [§13](#13-implementation-phases).

Paths are relative to `src/`. See [Architecture.md](../../Architecture.md) for the existing systems.

## 1. Summary

| Topic | Approach |
|---|---|
| Network model | **Authoritative server with thin clients.** Only the server runs `GameEngine`. Clients send the actions they want to perform. |
| Keeping clients in sync | **Each client keeps a full copy of the world**, received once when the game starts. After that, each update carries only the turn's **events** and the **fields that changed**. A short hash detects any desync. A full snapshot is sent again only when a player joins, reconnects, a desync is found, or a saved game is loaded (§5). |
| Hosting | **Listen server**: one player hosts, and the server runs inside their game. The host's own UI is a client too, connected in memory. Single player works the same way, with one player and no network. |
| Transport | **TCP** with length-prefixed JSON messages, behind a `Transport` interface. **UDP broadcast** only to find games on the LAN. An **in-memory transport** for the tests, the host and single player. |
| Players | Up to **8**. They share the turn queue with the NPCs, share their vision, and travel between maps together. |
| Death | A dead player leaves an indestructible **headstone** and keeps their items. Another player resurrects them next to it, for 500 SP, and they come back with 1 HP. The game is over when every player is dead. |
| Players fighting each other | Allowed, only with the explicit attack (`F`). Players are no longer `Citizen`s, so it doesn't involve the guards. If a player attacks a citizen, the guards turn against the whole party. |
| Joining | The host accepts, rejects or bans each player who asks to join, seeing their name and IP address (§9.4). |
| Disconnections | The character passes its turns until its player reconnects, and shows an **away marker** at the top right of its glyph. |
| Save games | Included: the full snapshot sent when a game starts is also the save file. The host saves whenever they want (§8). |
| New projects | `ConsoleRoguelike.Networking` (connections and messages, with no game knowledge) and `ConsoleRoguelike.Multiplayer` (game server, game client, replication, save games). Later, `ConsoleRoguelike.Server` for online play. |
| Existing projects | GameRules learns about several players, headstones and resurrection (§7.1). The Application talks to a `GameSession` instead of calling `GameEngine` and `Hero.SetNextAction` (§7.3). Neither knows about the network. |

Cheating is not a concern (the game is for groups of friends), so the clients receive the whole world, and there is no filtering of what each player may know.

## 2. Which network model, and why

This game has a few properties that decide the choice:

- **It's turn-based.** Nothing happens until a character acts, and a turn is a few small messages. Latency of 100–200 ms is fine. None of the techniques for real-time games (client-side prediction, lag compensation, rollback) are needed.
- **It isn't deterministic.** Randomness comes from an unseedable static `Rng`, from `new Random()` inline (in `TileMap`, `StealItemsAction`, the AI, `BerrycraftAbility`…), and from `Guid.NewGuid()` for every new item and character (Architecture §7.1).

| Model | How it works | Fit for this game |
|---|---|---|
| **Deterministic lockstep** (every machine runs the rules) | Peers exchange only inputs, and each one simulates the whole game. | **Poor.** Every source of randomness and every new ID would have to become deterministic, a large change across GameRules and Demo, and a single miss splits the game for good, with no way to repair it. |
| **Peer-to-peer** with no authority | Each peer owns its own character and broadcasts its changes. | **Poor.** Two players acting on the same thing (looting the same pile) have no referee, and NAT makes online P2P hard. |
| **Authoritative server, sending only events** | The server runs the rules, and clients apply the events to their own copy of the world. | **Fragile.** See §5.3. |
| **Authoritative server, sending events and changed state** *(chosen)* | The server runs the rules. Clients send intentions, and receive the events to present and the state that changed. | **Good.** Randomness stays on the server, so nothing has to become deterministic. A client can't drift from the server for long: the hash finds it, and a snapshot repairs it. It fits the existing design: actions are already command objects with a `Validate` step, and events are already what the UI presents. |

It meets the goals this way:

- **Not intrusive.** The rules don't know about the network. The server is a loop around the existing `GameEngine`.
- **Testable.** Servers and clients run in-process over the in-memory transport, with no sockets, no window and no timing issues (§10).
- **Ready for online play.** The transport can be swapped, and the server can run on its own (§9).

## 3. What can be kept separate, and what can't

The **networking** can be fully separate from the rules and the Application: connections, messages, serialization, sync, reconnection and LAN discovery live in the two new projects. Nothing in GameRules, Demo or Application references them, except where the Application starts a session.

**Several players in one world** is a rules change, not a networking one, and it can't be added from outside. Today the rules assume a single player in many places:

| Assumption | Where |
|---|---|
| One `Hero`, and the game is over when it dies (`IsHeroDead`) | `World`, `GameEngine.Next` |
| `ChangeMap` moves the hero and rebuilds the turn queue around it | `World.ChangeMap` |
| The visibility grid of each map is computed from the hero alone | `World.UpdateVisibility` |
| Rules that check `is PlayerCharacter` | `WalkAction` (transitions, borders), `ExecuteConversationChoiceAction`, `GameEngine.HandleInvalidAction`, `AttackBehavior`, `MapPopulator` |
| The UI acts on `World.Hero` (87 uses in 28 files) and calls `Hero.SetNextAction` directly | Application |

That work is done in GameRules with ordinary GameRules tests, before any networking (phase 2, §13).

## 4. Architecture

### 4.1 Projects

```mermaid
graph TD
    Server[ConsoleRoguelike.Server<br/>dedicated server, later] --> MP
    Server --> Demo
    App[Application] --> MP[Multiplayer<br/>game server, game client, replication, save games]
    App --> Demo
    App --> Rules
    MP --> Net[Networking<br/>transports, connections, messages]
    MP --> Rules[GameRules]
    Net --> Shared
    Demo --> Rules
    Rules --> Shared
```

| Project | Contents | Doesn't know about |
|---|---|---|
| **ConsoleRoguelike.Networking** | `Transport` / `Connection` interfaces with TCP and in-memory implementations, message framing, the `MessageSerializer`, the handshake, heartbeats, LAN discovery. | The game. It moves typed messages between endpoints. |
| **ConsoleRoguelike.Multiplayer** | `GameServer`, `GameClient`, the game's messages, full snapshots and changes, serializing actions and events by reference, save files. | SadConsole screens, MonoGame, and Demo content. Content types are found by reflection, as `WorldGenerator` does, and the world is built by a factory passed in by whoever hosts. |
| **ConsoleRoguelike.Server** *(later)* | A console app that hosts a `GameServer` with no window. | Rendering. |

GameRules already uses SadConsole only for `Point` and runs headless in the tests, so the server stack can run without a window.

### 4.2 Runtime roles

```mermaid
graph LR
    subgraph Host machine
        HUI[Host UI<br/>RootScreen] --> HS[NetworkGameSession]
        HS --> HC[GameClient<br/>replica World]
        HC <-->|in-memory transport| GS[GameServer<br/>authoritative World + GameEngine]
    end
    subgraph Other machine
        CUI[Client UI<br/>RootScreen] --> CS[NetworkGameSession]
        CS --> CC[GameClient<br/>replica World]
    end
    CC <-->|TCP| GS
```

- **`GameServer`** owns the real `World` and `GameEngine`. All world changes happen on **one server thread**, fed by a queue of incoming messages, so the rules never need to be thread-safe. Network I/O is asynchronous and only puts messages in that queue.
- **`GameClient`** owns a **replica `World`** with every map, character and item. It is built from the first snapshot and then changed only by the server's updates. It never runs `GameEngine`, and its NPCs' AI is never asked for anything.
- **The session's `Hero` is the local player's character.** `World` has no single hero (it has `Players`), so the screens read "the hero" from `GameSession.Hero`, and otherwise keep reading the world, inventories, maps and identities as they do today.
- **The host and single player are clients too**, through the in-memory transport. There's one code path for every player, and the UI on the game thread never shares objects with the server thread.

### 4.3 A turn, end to end

```mermaid
sequenceDiagram
    participant UI as Client UI
    participant C as GameClient
    participant S as GameServer
    participant E as GameEngine
    UI->>C: SubmitAction(WalkAction)
    C->>S: SubmitAction {requestId, action by reference}
    S->>S: Is it this player's turn? Do the references exist?
    S->>E: player.SetNextAction(action); Next(eventBag)
    E-->>S: events (this action and the NPC turns after it)
    S->>S: Compare the active map's state with the last one sent
    S->>C: StateUpdate {version, events, changes, hash, current turn} (the same message to every client)
    C->>C: Apply the changes to the replica, update visibility, check the hash
    C->>UI: Events to present (EventPresentationEngine)
```

`GameEngine.Next` already returns as soon as a character's `GetAction` returns `null`. With several players it returns when it's a player's turn and that player hasn't sent anything yet, so the turn logic barely changes. The server sends the update and waits for that player's next message. If the player is disconnected, the server makes them pass instead (§7.4).

## 5. Keeping clients in sync with light messages

### 5.1 What is sent, and when

| When | Message | Contents | Approximate size |
|---|---|---|---|
| Game start, a player joining or reconnecting, a desync, loading a saved game | `FullSnapshot` | The whole world: every map, inhabitant, item and pile, the turn queue, the round, faction hostility, the explored tiles. GZip-compressed. | About 18 maps of 128×64 tiles and a few hundred NPCs with their inventories: measured in phase 3 at about 1.5 MB of JSON and 100 KB compressed for 8 players. Sent once per game per player in normal play. |
| After every `GameEngine.Next` | `StateUpdate` | The events produced, the fields that changed, whose turn it is, a hash. | A step with no NPCs moving: about 200 bytes. With a dozen NPCs moving: 1–2 KB. |
| Invalid action | `ActionRejected` | The validation result. Only to the player who sent it. | Tens of bytes. |

Nothing else is sent. In particular:

- **Changing map sends nothing extra**: clients already have every map.
- **Visibility is not sent**: each client computes the party's field of view itself (§6.2), after applying an update.
- **Every client receives the same `StateUpdate`**: there is no per-player filtering, so the server serializes it once and sends the same bytes to everyone.

An example update, a player stepping east with nobody else moving:

```json
{"type":"StateUpdate","body":{
  "v":412, "turn":3, "round":57,
  "events":[{"t":"CharacterWalkedEvent","Character":{"e":3},"PreviousPosition":[5,32],"NewPosition":[6,32]}],
  "changes":[{"e":3,"set":{"position":[6,32],"resources.Sp.current":50}}],
  "hash":"9b1e44a0"}}
```

To keep messages small, entities are referred to by a **network ID**: a small number the server gives each entity in the snapshot, and to each new entity in the update that creates it. A `Guid` is 36 characters; most network IDs are 1–3.

### 5.2 How the server finds what changed

The server keeps, for each entity, a copy of the state it last sent. After each `Next` it captures the state again and compares the two, field by field. Only the fields that are different go in `changes`, plus the entities created and removed.

It only needs to look at the **active map** (its inhabitants, piles and tiles), the players and the world values (round, turn, faction hostility). Only the active map is simulated; the others are frozen until the party comes back. When the party changes map, it looks at both maps for that update. That keeps the comparison small and cheap: one map, never the whole world.

The comparison works on the captured state records (§6.3), not on the rules' classes, so it doesn't depend on any particular action or event. A new action or a new kind of item needs no networking code.

### 5.3 Why not send only the events

Sending only the events would save the `changes` part, but it isn't viable:

1. **Events don't describe every change.** The turn state (`StartTurn`, `Pass`, `EndTurn`), `LastAttacker` and the turn queue change without any event.
2. **Events carry references, not contents.** When a berry is created by `BerrycraftAbility`, or an empty flask after drinking a potion, the event refers to an item the client has never seen. The client needs its full state, which only a `created` entry carries.
3. **It would couple every rule to the network.** Each event would need code on the client that applies it exactly as the rules did. Every new rule would need that code too, and any difference would make the client drift with nobody noticing until the hash catches it. Comparing states needs nothing per rule.

The events still travel, but only to be **presented**, as they are now.

### 5.4 Why the first snapshot can't be avoided

The client could only build the world itself if world generation gave the same result on every machine from a seed. It doesn't: `MapPopulator`, the item blueprints and the enchantment rolls use the static, unseedable `Rng`, and every entity gets a `Guid.NewGuid()`. Making all of that seedable is the same kind of intrusive change that rules out lockstep (§2), for a saving of one message per game. The snapshot also covers everything a seed couldn't: joining, reconnecting and loading a saved game.

### 5.5 Detecting and repairing a desync

1. **Versions.** Every update has a version one higher than the last. TCP keeps them in order, so a gap means a bug, and the client asks for a resync.
2. **Hashes.** Each update carries a hash of the same state the server compared (the active map, the players and the world values), after the change. The client hashes its replica the same way after applying the update. A mismatch is logged with both values and the version, and the client sends `RequestResync`.
3. **Repair.** The server answers a resync with a `FullSnapshot` to that client only. The game doesn't stop for the others.

A desync can only come from a bug: state the capture misses, or an update applied wrongly. The tests in §10 compare the whole replica with the server's world after many turns, so such bugs show up there first.

## 6. The replica world

### 6.1 Actions and events by reference

Actions and events contain live objects (`BuyItemsAction(List<Item> items, Trader seller)`, `CharacterWalkedEvent(Character character, …)`). On the wire every object becomes a reference, and the receiver resolves it against its own world:

| Object | Reference |
|---|---|
| Characters, items, trade stands, signposts, headstones (anything with a `Guid`) | `{"e": <network ID>}` |
| A pile of items on the ground (`ItemContainer`, keyed by position) | `{"pile": [<map network ID>, x, y]}` |
| Abilities, conversation choices, enum values | Their type name or value, as in the identity files |
| `Point`, numbers, strings | As values |

A single generic serializer handles every action and event by reflection: they already take their values in the constructor and expose them as properties with matching names (`items` → `Items`). Types that don't follow that pattern get a small converter. Only the concrete `CharacterAction` and `Event` types of the loaded game assemblies are accepted.

On the server, a reference that doesn't exist rejects the action before `Validate` runs. On the client, characters and items that left the world (a dead wolf, an eaten apple) stay resolvable until their events have been presented.

**Conversations** need one more piece: today `DialogState` creates the `Dialog` in the UI and passes it inside `ExecuteConversationChoiceAction`. On the server, each player gets their own `Dialog`, and the client only sends the choice.

### 6.2 Visibility

With shared vision, each map keeps a single visibility grid, as now. It becomes the union of the fields of view of every living player on the map, and the explored tiles are shared by the party. Field of view only depends on the tiles, the inhabitants and the players' vision ranges, which the replica has, so every client computes it with the same `World.UpdateVisibility` after applying an update. The explored tiles are part of the full snapshot, for reconnecting and loading.

### 6.3 Capturing and restoring state

Snapshots, change detection and save games all need to read and rebuild the full state of characters and items, including what's private today: equipment applied without re-running its mutators, base skills without re-running the leveling handlers, raw stat values, and so on.

Each stateful type in GameRules gets a `Capture()` method that returns a plain state record, and a way to restore from it (a constructor or a `Restore` method). The types are `BaseCharacter`, `BaseHumanoid`, `PlayerCharacter`, `BaseItem`, `ItemContainer`, `TradeStand`, `Headstone`, `TileMap` and `World`, plus the Demo types with their own state (material, fabric, signpost message…). The state records live in GameRules, next to the types they describe. Turning them into JSON lives in Multiplayer.

The AI's internal state (current target, roaming destination) is **not** captured. Clients never run the AI, so they don't need it. After loading a saved game, NPCs choose their targets again (§8).

Smaller GameRules changes:

- **Maps need an ID** (a `Guid`). Today a `TileMap` has none.

## 7. Changes to the existing projects

### 7.1 GameRules

| Change | Detail |
|---|---|
| `World.Players` | The list of player characters, in turn order. `Hero` disappears from GameRules; single player is a world with one player. |
| Game over | `AllPlayersDead` replaces `IsHeroDead`. `GameEngine.Next` stops when every player is dead, and the new `AllPlayersDiedEvent` ends the game. |
| Visibility | The union of every living player's field of view (§6.2). |
| Changing map | The party travels together. When a living player takes a transition or walks out through a border, every other living player is placed at the nearest free tiles to them at the destination. `ChangeMap` puts every living player first in the turn queue, in their order, starting with the one who took the exit. Headstones stay where they are (§7.2). |
| Turn order | Unchanged: players are characters in the same turn queue. |
| Food | Unchanged: every living player eats, once per round. |
| Players attacking players | Possible through `AttackState` (`F`), and it deals its damage, but it never causes hostility: players are always allies. The victim doesn't become hostile and no faction becomes hostile. Players are only of the `Player` faction (§7.3), so the guards stay out of it too. |
| Attacking a citizen | Unchanged: the `Citizen` faction turns against the `Player` faction, so the guards attack every player. |
| `GameEngine.OnInvalidActionResult` | Also reports which player performed the action, so the server only tells that player. |

### 7.2 Headstones and resurrection (GameRules)

| Part | Detail |
|---|---|
| Dying | `PlayerCharacter.Die` removes the player from the map and the turn queue as now, then places a **`Headstone`** on the tile where they died, which refers to the dead player. New event: `HeadstoneRaisedEvent(headstone, position)`. The player stays in `World.Players`, marked as dead. |
| The headstone | A `TileInhabitant` like the signpost: it blocks movement, not vision, allows items beneath it, and can't be attacked or destroyed. |
| A dead player's items | They stay with the dead player, so they come back with them. Today `BaseHumanoid` drops everything on death; players stop doing that. |
| `ResurrectAction(headstone)` | Validation: the performer is a living player; the target is a headstone on the current map; it is next to the performer, with the same rule as melee attacks (`IsAdjacent`, the 4 orthogonal neighbours). Cost: **500 SP**. |
| The ritual's duration | It comes from the existing SP rules, with no new mechanic: SP can go negative, every turn adds the maximum SP back, and a character with 0 SP or less passes. A hero with 100 max SP who starts the ritual at the start of their turn ends at −400 SP, passes the next 4 turns (−300, −200, −100, 0), and plays again on the 6th: 5 turns spent. The cost is a fixed 500 SP, so a hero with more max SP recovers sooner (4 turns with 150 max SP). |
| When the player comes back | At once, when the action is performed. The reviver's lost turns are the price, not a wait: the ritual can't be interrupted. |
| Resurrecting | Removes the headstone, puts the dead player on its tile with 1 HP and everything else as it was when they died, and inserts them in the turn queue right after the player who resurrected them. New event: `PlayerCharacterResurrectedEvent(performer, resurrected, position)`. |
| Leaving the map | The headstone stays on its map. The dead player has to be carried back there to be resurrected, which is possible because maps keep their state. |
| Dead players | They have no turns and don't eat. Their client keeps showing the game (§7.4). |

### 7.3 Demo

- `WorldGenerator` creates one hero per player, from a list of player names, placed at the nearest free tiles to the current starting position, in lobby order.
- **`Hero` is only of the `Player` faction**: it stops adding `Citizen`. Two things depended on it:
  - `Bandit` targets "any `Citizen` that isn't `Criminal`", so bandits would ignore the players. They also target the `Player` faction.
  - The faction tests and fixtures that expect the hero to be a `Citizen` (`CharacterFactionsTests`, `BanditTests`, `HostilityTests`, `CityDefenseTests`…) are updated.
- `AttackBehavior` and `MapPopulator` already treat every `PlayerCharacter` the same. They get tests with several players.

### 7.4 Application

| Change | Detail |
|---|---|
| `GameSession` interface | `Update(EventBag)` replaces `Engine.Next`, and `SubmitAction(action)` replaces the 22 calls to `Hero.SetNextAction`. It also tells whose turn it is and which players are away. The first implementation, `LocalGameSession`, wraps `GameEngine` as today. This step changes nothing for the player and comes first. Later `NetworkGameSession` (around `GameClient`) replaces it for every mode, single player included. |
| `RootScreen` | Takes a `GameSession` instead of creating `GameEngine`. |
| Outside your turn | Everything that doesn't send an action still works: moving the cursor and looking at tiles, opening the inventory, skills, loot, shop and stealing screens, reading the log, opening and reading conversations. Anything that would send an action (walking, attacking, picking up, buying, selling, stealing, equipping, conversation choices…) is ignored with a log message ("It's not your turn"). Two conversation choices only affect the screen, so outside your turn they are handled locally: Bye/Leave closes the conversation, and Trade opens the shop to browse. |
| Trading during your turn | Choosing Trade costs no SP, so the turn stays with the player while the shop is open, and the engine waits for them: each purchase or sale is its own action, sent when the player confirms it. Same for the stealing screen. |
| Walking into characters | `WalkCommand` attacks a character of one of the hero's enemy factions, or one hostile to the hero: it has the `Player` faction as an enemy, it is personally hostile to the hero, or it is a guard following the city's hostility to the players. Walking into any other character is blocked with "is in your way", unless it has a conversation, which opens as now. Attacking it takes `F`. The hero's enemy factions are `Criminal` and `Wilderness`, so bandits and wild animals are attacked by walking into them. Other players are blocked. Non-character targets are unchanged (signposts are read, trade stands open their shop, headstones resurrect). |
| Updates while in another screen | The client applies every update as it arrives, even while the inventory or a shop is open. Open screens refresh after an update, and close if what they show is gone (the pile was looted, the trader died). |
| One action at a time | After sending an action, input waits for the answer, as it already waits while events are presented. |
| Whose turn it is | Shown in `InhabitantInfoScreen`, which also marks disconnected and dead players. |
| Player colours | Each player slot has its own colour, assigned in lobby order. The glyph stays the hero's (288). |
| Away marker | A disconnected player's glyph gets a small marker in its top-right corner. It's drawn as a SadConsole `CellDecorator`, an extra glyph drawn over the cell with its own colour, so the player's own glyph doesn't change. |
| Headstone | Drawn like other inhabitants. Walking into a headstone resurrects (like walking into a signpost reads it), and looking at it shows whose it is. |
| Death | `PlayerCharacterDiedEventPresenter` no longer opens the game over screen. It writes "<name> has died" in the log, and on the dead player's own client, that another player can resurrect them at their headstone. The camera then follows the first living player. `AllPlayersDiedEvent` opens the game over screen for everyone. |
| Menus | A start menu: New game / Load game / Host / Join (with the LAN game list and an address field) / Exit. A lobby with the players, their colours, ready status, and Start for the host. Esc during a game opens a menu: Save (host only) and Leave, which for the host ends the game for everyone, after a confirmation. |
| Join requests | The host sees a panel with the name and IP address of each player asking to join, with Accept / Reject / Ban (§9.4). During a game it doesn't stop play: it stays in a corner until answered. A joining player sees "Waiting for the host…". |
| Messages | Players joining, leaving and reconnecting, and rejected actions, go to the log. Many presenters write "You …" for any `PlayerCharacter` (bought, equipped, attacked…); they must compare with the session's `Hero` and name the other players instead. |

**Identities** (as `CLAUDE.md` requires for new things on screen):

| Identity | File | Data |
|---|---|---|
| `Headstone` | `TileInhabitants.json` | Name "Headstone", glyph **158** (`₧`), bright purple `[ 180, 70, 255 ]`, distinct from the weapon rack's magenta `[ 255, 85, 255 ]`. |
| Player colours | New `Players.json`, with its own provider | 8 colours, readable on black and different from the NPCs' (Q23). |
| Away marker | `Players.json` | Glyph **297**, a new glyph: a small "z" in the top-right 3×4 pixels of the cell, drawn into the empty slot 297 of `DefaultFont.png`. Yellow `[ 255, 255, 85 ]`. |
| `ResurrectAction`, the new events, menu, lobby, join request and log texts | The identity files of their kind | Names and text templates. |

## 8. Save games

The full snapshot already contains everything needed to restore a game, so save games cost little more than writing it to a file:

| Part | Detail |
|---|---|
| File | The `FullSnapshot` JSON, GZip-compressed, with the protocol version and build fingerprint. A save from a different protocol version is refused. One from a different build of the same version is loaded, since the build changes with every change to the code; if its world can't be restored, loading says so. (Changed in phase 7: refusing other builds, as for clients, lost every save after each change.) |
| Saving | Only the host (in single player, the player), whenever they want, from the Esc menu. The server writes the snapshot on its own thread between two `Next` calls, so the saved world is always between two actions. Saves are kept after loading. |
| Save names | The host names each save, and each save is a new file. A name already used is rejected with a message, comparing without case, since Windows file names ignore it. Names only allow letters, digits, spaces, `-` and `_`, so they are always valid file names. |
| Where | A `saves` folder found the same way as the `logs` folder (`LogSystem.FindLogsDirectory`): the project root while developing, next to the game otherwise. The ban list goes next to it, in `bans.json`. |
| Loading | Load game lists the saves by name, newest first, with their date and players, and starts a server from the chosen file instead of generating a world. In multiplayer, the players then join the lobby, and each one gets back the character with their name. Characters whose players don't join pass their turns, with the away marker, until they join. |
| Not restored | The AI's internal state (§6.3). After loading, NPCs that were chasing someone choose their target again. |

The extra work over the snapshot is the menu entries, the file handling, and the version check.

## 9. Protocol

### 9.1 Transport and framing

- **TCP**, one connection per client. Every game message has to arrive, and in order, which is what TCP guarantees. Its weak point, a delay when a packet is lost, doesn't matter for a turn-based game.
- **Frames:** a 4-byte little-endian length, followed by the message. Messages larger than 16 MiB close the connection, so a broken client can't make the other side allocate huge buffers.
- **Envelope:** `{ "type": "StateUpdate", "body": { … } }`. The type is looked up in a fixed table of message types. Newtonsoft's `TypeNameHandling` is never used: it lets the sender choose which .NET type gets created, a well-known way to run code on the receiver.
- **Short field names** in the frequent messages (`StateUpdate`, `SubmitAction`), no indentation, and network IDs instead of `Guid`s (§5.1). Only `FullSnapshot` is compressed.
- **Heartbeat:** a `Ping`/`Pong` every 2 s. After 10 s of silence the connection counts as lost. TCP alone can take minutes to notice a dead connection.
- **Ports:** TCP 47700 for games and UDP 47701 for LAN discovery, both configurable. Windows asks the host to allow them through the firewall the first time.

### 9.2 Messages

| Phase | Client → Server | Server → Client |
|---|---|---|
| Handshake | `Hello {protocolVersion, buildFingerprint, playerName}` | `AwaitingApproval`, then `Welcome {playerId}` or `Rejected {reason}` (different build, game full, name in use, game already started and the name isn't one of its players, declined by the host, banned) |
| Lobby | `SetReady {ready}`, `StartGame` (host only) | `LobbyState {players, hostId}`, `GameStarting` |
| Game | `SubmitAction {requestId, action}`, `RequestResync {lastVersion}`, `Leave` | `FullSnapshot {version, world}`, `StateUpdate {version, events, changes, turn, round, hash}`, `ActionRejected {requestId, result}`, `PlayerConnectionChanged {playerId, connected}` |
| Any | `Ping`, `Pong` | `Ping`, `Pong`, `Disconnect {reason}` |
| LAN discovery (UDP) | `DiscoverGames` (broadcast) | `GameAnnouncement {name, version, players, maxPlayers, tcpPort, inLobby}` |

- `protocolVersion` changes whenever the messages change. `buildFingerprint` is a hash of the GameRules, Demo and Multiplayer assembly versions: different builds may have different content or rules, so they don't play together.
- The client **never says who performs an action**. The server knows which player each connection belongs to.
- **Game over** needs no message of its own: `AllPlayersDiedEvent` arrives in a `StateUpdate`.

### 9.3 Disconnections and reconnection

- A disconnected player's character stays in the game and **passes its turns**. The server does this itself, with no change to the rules. Every client is told through `PlayerConnectionChanged` and shows the away marker.
- The character is otherwise a normal character: it travels with the party, can be attacked, eats, and can die (Q25).
- **Reconnecting is by name.** A `Hello` with the name of a player of the game takes that character back and receives a `FullSnapshot`. There is no time limit. A name is enough because players don't cheat, and it still works after the client crashed or the computer restarted.
- If the **host** leaves, the game ends for everyone (the server runs in the host's game).

### 9.4 Accepting players

There's no password. Instead, the host decides on each player who asks to join:

1. The server checks the `Hello` (build, name, room in the game). If it fails, it answers `Rejected` at once, without bothering the host.
2. Otherwise it answers `AwaitingApproval` and shows the host the player's name and IP address, with **Accept**, **Reject** and **Ban**.
3. Accept sends `Welcome`. Reject sends `Rejected`; the player can ask again. Ban sends `Rejected` and adds the IP address to the ban list, so later requests from it are rejected at step 1 without asking the host.

Requests wait until the host answers; there's no time limit. The host's own client and single player are accepted without asking. Bans are kept between games in `bans.json` (§8), and the host's menu lists them with an option to remove each one. A player reconnecting with their name from the same IP address they had is accepted without asking; from another address, the host is asked as for a new player.

## 10. Testing

Following [Testing.md](../../Testing.md), with two new test projects, `ConsoleRoguelike.Networking.Tests` and `ConsoleRoguelike.Multiplayer.Tests`.

| Level | What | How |
|---|---|---|
| Networking | Framing (messages split across reads, several in one read, size limit), envelopes, handshake, heartbeat timeouts, disconnections | In-memory transport, plus a transport that delays and splits messages on purpose. A few tests over real TCP on `127.0.0.1` with port 0. |
| State round trips | Capture → JSON → restore → capture gives the same state, for **every** concrete character, item and inhabitant type, with enchantments, materials, equipment, buffs and headstones | Found by reflection, like the identity-completeness tests, so new content is covered automatically. |
| Actions and events | Every concrete `CharacterAction` and `Event` type survives serialization by reference | Same, by reflection. |
| Rules with several players | Turn order, the party changing map, shared vision, headstones, resurrection, game over, food, attacks between players and the faction rule | GameRules and Demo tests with `TestWorldBuilder`, no network. |
| Replication | After every update of a long game (many turns, NPCs fighting, items created and destroyed, map changes, deaths and resurrections), the **whole** replica world equals the server's, not only the hashed part. Updates applied out of order or corrupted on purpose lead to a resync that repairs the replica. | Several `GameClient`s against a `GameServer` in-process, over the in-memory transport. |
| Sessions | Rejected actions, actions out of turn, disconnected players passing, reconnecting by name, accepting, rejecting and banning players, save and load giving the same world | Same. |
| UI | Menus, lobby, input outside your turn, away marker, headstone, the camera after dying | The headless UI tests, with a session over the in-memory transport. |
| Real game | A host and a client in two hidden-window processes on `127.0.0.1`, both driven by key presses | The hidden-window method from `CLAUDE.md`. The full window only to check how the menus, lobby, player colours, away marker and headstone look. |

## 11. Decisions

### 11.1 Agreed

| # | Topic | Decision |
|---|---|---|
| Q1 | Players on different maps | No. The party travels together: when a player takes an exit, everyone goes. |
| Q2 | Turns | Players take turns in the same queue as the NPCs. |
| Q3 | Vision | Shared by the whole party. |
| Q4 | Death | A headstone is placed where the player died. Another player resurrects them with a resurrect action, next to the headstone, with 1 HP. The headstone disappears then. |
| Q5 | Players attacking each other | Allowed, only explicitly, and only as harm: players are always allies, so it causes no hostility of any kind. Attacking a citizen turns the guards against the whole party. |
| Q6 | Disconnected players | Their character passes its turns until they reconnect, with a small away marker at the top right of its glyph. |
| Q7 | Host leaving | The game ends for everyone. |
| Q8 | Single player | Goes through a local server, like multiplayer. |
| Q9 | Maximum players | **8.** Nothing technical gets worse: the server sends the same update to every client, and 8 connections are nothing for TCP. The costs are in the game, not the network: everyone waits longer for their turn, and in narrow cavern passages a party of 8 is placed further apart after changing map. |
| Q10 | Player characters | Everyone starts as the current hero, with their own name and colour. |
| Q11 | Message format | JSON. |
| Q12 | Save games | Included, because the full snapshot makes them cheap (§8). |
| Q13 | Outside your turn | Anything that doesn't send an action to the engine. |
| Q14 | First online target | Direct IP and port forwarding. |
| Q15 | Turn timer | None. |
| Q16 | GameRules changes | Approved as proposed. |
| Q17 | Network library | Only .NET (`System.Net.Sockets`). |
| Q18 | A dead player's items | They stay with the dead player and come back with them. |
| Q19 | Attacks between players and the guards | The hero stops being a `Citizen`, so attacks between players don't involve the faction rule. |
| Q20 | Resurrection cost | 500 SP, so the ritual takes 5 turns of a hero with 100 max SP. |
| Q21 | Conversations outside your turn | They can be opened and read. Choices wait for the turn, except Bye/Leave and Trade, which only affect the screen and are handled locally. On your turn, the shop opened by Trade keeps the turn until the player buys, sells or leaves: each purchase, sale or theft is its own action. |
| Q22 | Destroying a headstone | Impossible. It is bright purple, to be easy to spot. |
| Q23 | Player colours | Assigned by lobby order from a fixed list of 8. |
| Q24 | Saving | The host saves whenever they want, and saves are kept after loading. |
| Q25 | Disconnected characters | Not protected: they can be attacked, starve and die. |
| Q26 | New players joining a game in progress | Not allowed: only players of the game can reconnect. |
| Q27 | After game over | Back to the lobby with the same players. |
| Q28 | Access control | No password. The host accepts, rejects or bans each player asking to join, seeing their IP address. |
| Q29 | Glyphs | The headstone uses 158 (`₧`). The away marker is a new glyph, 297. |
| Q30 | When the resurrected player comes back | At once. The reviver then passes 4 turns because of the negative SP. |
| Q31 | Resurrection cost with more max SP | A fixed 500 SP: heroes with more max SP recover sooner. |
| Q32 | Bandits and players | Bandits also attack the `Player` faction. |
| Q33 | Walking into characters | Characters have **enemy factions** they are always hostile to (and NPCs chase in sight). Walking into a character attacks it if it belongs to one of the hero's enemy factions (`Criminal`, `Wilderness`), has `Player` as an enemy faction, or is personally hostile to the hero. Every other character blocks the way. Bandits' enemies are `Player` and `Citizen`. |
| Q34 | Ban list | Kept between games, in a file on the host's computer, with a list in the host's menu to remove bans. |
| Q35 | Reconnecting | No approval needed from the same IP address; approval needed from another one. |
| Q36 | Save files | A new file every time the host saves, with a name the host chooses. Names already used are rejected. |

Also decided while adapting the plan, given that cheating isn't a concern: clients receive the whole world, nothing is filtered per player, reconnecting is by name, and there's no encryption.

## 12. Risks

| Risk | Mitigation |
|---|---|
| The capture misses some state, so the replica differs from the server. | The hash shows it at the next update and a snapshot repairs it. The replication tests compare the whole world after long games, and the round-trip tests cover every type by reflection. |
| A field changes on a map that isn't the active one. | Only the active map is simulated today. A test fails if anything outside the compared state changes during `Next`. |
| Screens open outside your turn show things that another player's action has just changed or removed. | Screens refresh after every update and close when their subject is gone. The server rejects actions on items that no longer exist. |
| Each extra player makes everyone wait longer. | Looking around, inventory, skills and shops all work outside your turn. |
| The firewall blocks the ports. | The lobby shows the address and port, and explains the firewall prompt. |
| The first snapshot is larger than expected. | Measured in phase 3: about 100 KB compressed for 8 players. If needed, maps not yet visited can be sent when the party first enters them. |
| Removing `Citizen` from the hero, and the new walking rule, change how NPCs and walking treat the player in ways not listed here. | The existing faction, AI and command tests run with the change in phase 2, and every test that changes is reviewed, not just updated. |
| A join request arrives in the middle of a fight. | The panel doesn't stop the game, and the request waits until the host answers. |

## 13. Implementation phases

Each phase ends with every test passing and the single-player game working as before.

| Phase | Content | Network? |
|---|---|---|
| 1 | `GameSession` in the Application, with `LocalGameSession`. Nothing changes for the player. **Finished.** | No |
| 2 | Several players, shared vision, the party changing map together, headstones and resurrection, the hero leaving the `Citizen` faction with the bandit and walking rules (§7.1–§7.3), tested without network. Also in this phase, to keep the game working: `GameSession.Hero` replaces `World.Hero` in the screens, the presenters and identity of the new events and the headstone, and the map camera following the local hero. Characters also got enemy factions (Q33), and attacks between players cause no hostility. **Finished.** | No |
| 3 | Capture/restore of the game state, map IDs, network IDs, serializing actions and events by reference, round-trip tests. Measure the size of the full snapshot. Done as Architecture.md §4.9 and §11 describe: entities implement `Restorable`, other objects are captured as value objects by a constructor/property naming convention, and the new `ConsoleRoguelike.Multiplayer` project has the JSON, network ids and short type names. Measured: a generated world with 8 players is about 1.5 MB of JSON and **100 KB compressed**. **Finished.** | No |
| 4 | `ConsoleRoguelike.Networking`: transports, framing, messages, handshake, heartbeat. Done as Architecture.md §12 describes. Joining asks a `JoinApprover`, where phase 6 plugs in the host's Accept / Reject / Ban panel; the game's own rules (reconnecting by name, game full) also live there. **Finished.** | Yes |
| 5 | `ConsoleRoguelike.Multiplayer`: `GameServer`, `GameClient`, change detection, hashes, resync, disconnected players, reconnecting, tested in-process. Done as Architecture.md §11 describes. Also the server side of the lobby (host, ready, start, approvals by the host's `JoinApprover`, back to the lobby when everyone is dead), which phase 6 gives screens to. A step with the NPCs' turns is about **650 bytes**. **Finished.** | In memory |
| 6 | Application: `NetworkGameSession` for every mode, menus, lobby, join requests and bans, turn display, player colours, away marker, headstone, glyph 297. Tried with two hidden-window processes. Done as Architecture.md §6.1 describes: an `ApplicationScreen` goes from the start menu (New game, Host, Join, Exit) to the lobby and the game; single player has its own server in memory; Esc opens a pause menu (Resume, Leave). Load game and Save come with phase 7, and the LAN game list with phase 8. The menu and log texts are written in the screens, as the existing screens do. **Finished.** | Yes |
| 7 | Save games. Done as Architecture.md §11.5 and §6.1 describe: Save in the pause menu for the host and single player, Load game in the start menu. A save is a new GZip-compressed JSON file with its information first and the world, and keeps whether it was single player and who hosted it, so loading plays it alone or hosts it with the same host character. Saves from other builds of the same protocol version load (§8). **Finished.** | No |
| 8 | LAN discovery. Done as Architecture.md §12 and §6.1 describe: hosts answer searches on UDP 47701 with their game's announcement, and the join screen lists the games found, filling the address and port of the one chosen. Announcements carry an id of the game, since one host can answer from several addresses. **Finished.** | Yes |
| 9 | Online: `ConsoleRoguelike.Server`, message limits. Done as Architecture.md §13 and §12 describe. The dedicated server is a console app: players asking to join are accepted, rejected or banned from its console (or everyone not banned with `--accept-all`), it saves with `save NAME` and plays a save with `--load`, and it is announced on the local network. Whoever leads its lobby starts the games, and the game goes on when they leave. Servers limit what clients send (64 KiB a message, 50 messages a second) and how many clients can be joining at once (32, 4 per address). **Finished.** | Yes |

When the work is done, Architecture.md gets sections for the two new projects and the changes to the existing ones.
