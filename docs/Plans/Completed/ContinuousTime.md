# Plan – Continuous time

**Status: finished.** Every phase in [§9](#9-implementation-phases-and-tests) is implemented, and the game was tested manually on 2026-12-16. The result is described in [Architecture.md](../../Architecture.md) (§2.4, §4.1, §11.1). Every decision is in [§10.1](#101-taken). The performance work was left for the optimization session ([§7.5](#75-performance-now-and-in-the-optimization-session)).

Paths are relative to `src/`. See [Architecture.md](../../Architecture.md) for the existing systems (§2.2 the loop, §2.3 turns, §11 multiplayer).

Contents:

1. [Summary](#1-summary)
2. [Requirements](#2-requirements)
3. [What ties the game to turns today](#3-what-ties-the-game-to-turns-today)
4. [How the two time systems work](#4-how-the-two-time-systems-work)
5. [How they are decoupled](#5-how-they-are-decoupled)
6. [Screens and input](#6-screens-and-input)
7. [Risks and issues](#7-risks-and-issues)
8. [Bugs that exist today](#8-bugs-that-exist-today)
9. [Implementation phases and tests](#9-implementation-phases-and-tests)
10. [Decisions](#10-decisions)
11. [How this was checked](#11-how-this-was-checked)

## 1. Summary

**The proposal: a tick is one round of the turn queue that doesn't wait for anybody.** Both modes share the characters, actions, validation, turn lifecycle, round counter, events and synchronization. They only differ in who decides that the next turn can be played:

| # | | Turn-based | Continuous |
|---|---|---|---|
| 1 | What advances the game | The awaited player's action | The server's clock, every 0.5 s |
| 2 | Who can send an action | The current player | Every living player, at any moment |
| 3 | When it is performed | At once | On the next tick |
| 4 | A player without an action | The game waits | It does nothing and its turn ends |
| 5 | An action that doesn't consume the turn | The player keeps the turn | The turn ends anyway |
| 6 | An invalid action | The player is asked again | The player is told, and the turn ends |
| 7 | A disconnected player | Its turns are passed | It does nothing on each tick |

The current architecture suits this well: the server is authoritative, a single loop owns the world, and actions are already queued in the character. The engine's change is small. Most of the work and risk is in the rules and screens that assumed the world stands still while the player thinks.

What the decisions mean in play:

| # | Consequence | Where |
|---|---|---|
| 1 | An idle player runs out of food in **8 min 16 s** and is dead at **9 min 06 s**. Hunger will be tuned later. | R1, Q1 |
| 2 | Walking is **2 steps per second**, the baseline until the tick rate is raised. | R2, Q2 |
| 3 | An exit takes **every living player**, and closes everything they had open except the pause menu and the save screen. | §4.4, Q3, Q21 |
| 4 | A fight has to be paused **from the map**: in a shop it is `Esc`, then `Tab`. One wolf kills an idle new hero in 5 s. | R4, Q5 |
| 5 | **Eight bugs of today's game** are fixed first, as part of this feature. | §8, Q17 |
| 6 | **Working correctly and reliably comes before speed.** Ticks can hitch until the optimization session. | R9, §7.5 |
| 7 | **A game without a living player connected waits.** Saving and loading again allows choosing a living character. | §4.7, Q25 |

## 2. Requirements

As you described them. They aren't open questions.

1. A tick happens at a set interval, 0.5 s to start with, easy to change.
2. Actions are sent as now, queued and performed on the tick. The same goes for NPCs, so a player standing still sees them act.
3. A character without an action when the tick starts does nothing.
4. Every tick is a turn and consumes it, whatever the character did, so end of turn effects happen.
5. A button switches between continuous and turn-based time. Switching when combat starts comes later.
6. Turn-based time keeps today's rules and works as today, except for the bugs of §8 and the decisions of §10.1 that apply to both modes.

## 3. What ties the game to turns today

| # | Place | Assumption | Change |
|---|---|---|---|
| 1 | `GameEngine.Next` | Plays until a player has no action, then returns | Becomes the turn-based system, untouched in behavior |
| 2 | `GameServer.PerformActionAsync` | Only the current player sends, and each action advances the game | Asks the time system |
| 3 | `GameServer` loop | Only messages cause work | Also receives ticks |
| 4 | `GameServer.PassTurnsOfAwayPlayers` | The game is always waiting for someone | Asks the time system who is awaited, possibly nobody |
| 5 | `GameServer._currentRequest` | One request in progress | One per player |
| 6 | `GameClient.IsMyTurn` | Current character and `PlayingTurn` | Asks the time system |
| 7 | `GameClient._actionPending` | Any update answers the action that was sent | Only valid in turn-based time |
| 8 | `MainScreen` | Input waits while events are presented, as nothing happens meanwhile | Can't block on a world that always moves |
| 9 | `DialogState` | Some choices are local only outside the hero's turn | In continuous time every choice that doesn't change the world is local (Q10) |
| 10 | `InhabitantInfoScreen.UpdateTurn` | There is always somebody's turn to show | Shows the time mode |
| 11 | Validation of several actions | The world hasn't changed since the screen showed it | Validates again what can change within a tick (R6) |
| 12 | `PlayerCharacter`, AI, announcements | A round lasts as long as the players take | A round lasts 0.5 s (R1, R5) |
| 13 | `DefaultState` | A repeated key is a new press, which is harmless for actions | `Tab` only switches on the press, not on repeats (R20) |
| 14 | `RootScreen.OnWorldUpdated` | Only some screens care about the party travelling | Every screen and state has a rule for it (§4.4) |

## 4. How the two time systems work

### 4.1 Turn-based

Today's loop, moved without changes: start the turn, ask for an action, return if the player has none, perform it, end the turn when it is consumed, advance. `ConsumesTurn`, invalid actions, away players and travelling work as now, with the fixes of §8.

### 4.2 Continuous

```mermaid
sequenceDiagram
    participant A as Player A
    participant B as Player B
    participant S as GameServer (single loop)
    participant E as GameEngine
    participant K as TickClock
    A->>S: SubmitAction(buy)
    S->>S: A.SetNextAction(buy)
    B->>S: SubmitAction(walk)
    S->>S: B.SetNextAction(walk)
    K->>S: tick
    S->>E: Tick(eventBag)
    E->>E: A: buy, end turn
    E->>E: B: walk, end turn
    E->>E: player C: no action, end turn
    E->>E: each NPC: AI action, end turn
    E->>E: CurrentRound++
    S-->>A: one StateUpdate
    S-->>B: the same StateUpdate
```

Rules of a tick:

1. It plays from the current character until the round ends, through the same turn queue.
2. Each character is asked for **one** action. Then its turn ends, with `EndTurn`, whether the action consumed the turn, didn't, was invalid or didn't exist.
3. **Players act before NPCs** (Q11), so what a player does is resolved against what that player saw. NPCs only move inside a tick. The only things that can change it first are the players earlier in the queue (Q13), an action that arrived after the tick, and the partial tick after switching to continuous (§4.3, case 1). Whatever the cause, an action is validated when it is performed, and if it became invalid it isn't performed and the player is told.
4. Characters act one after another, each on the world the previous one left. Nothing is simultaneous, so two players can't take the same item or tile.
5. A tick is atomic on the server's loop. Messages and saves happen between ticks, so a save never has half a tick.

Players aren't first in the queue today: in a generated world with 4 players they are at indexes 8 to 11 of 47, after the characters of the level. So at a round boundary the queue is **rotated** until the first player is at the front, when a tick starts and when switching to turn-based time. Players are always contiguous in it, so the cyclic order of all characters stays the same. A game that never uses continuous time is never rotated.

### 4.3 Switching

```mermaid
stateDiagram-v2
    [*] --> Continuous: new game, or saved in continuous time
    [*] --> TurnBased: saved in turn-based time
    TurnBased --> Continuous: Tab. The next tick finishes the current round
    Continuous --> TurnBased: Tab. Waits for the first living player
```

| # | Case | What happens | Why it is safe |
|---|---|---|---|
| 1 | To continuous, in the middle of a round | The first tick plays only the rest of that round | Who already played doesn't play again, and who didn't isn't skipped |
| 2 | To continuous, after free actions on the current turn | That player gets its one action on the tick | The turn isn't started twice |
| 3 | To turn-based | Between ticks. At a round boundary the queue is rotated (§4.2) before the engine continues, so a player is awaited | Switching doesn't give the NPCs a move, so it works as a pause. Without that rotation it does, right after the tick that finished a partial round |
| 4 | Switched back before any tick | The queue is as it was left | Pressing repeatedly does nothing |
| 5 | Two players press at once | The message says the wanted mode instead of "toggle" | They don't cancel each other |
| 6 | Queued actions when switching to turn-based | Discarded (Q12) | Nothing fires after pausing |
| 7 | A tick already on the server's queue when switching | It does nothing in turn-based time | No extra round |
| 8 | An action sent before seeing the switch to turn-based | Discarded too, as it carries the version it was chosen on (§4.5) | Otherwise an action on its way would be performed at once, through the pause |
| 9 | `Tab` is held | One switch. It switches again after being released | The key repeat would switch 45 times in 3 s |
| 10 | A key held while somebody pauses | Ignored until released | Held movement would play turns at 10 steps per second right after pausing |

The clock restarts when switching to continuous, so the first tick is a whole interval later.

### 4.4 Travelling

Whoever takes an exit takes every living player with them, disconnected ones included, whatever they were doing (Q3). The dead stay at their headstones, as now. The rules for the screens apply to both time modes, as today's turn-based game already has these problems for the players who are waiting.

**The world.** The engine must return as soon as the map changes, as now, because presenting a map change and later events from one update crashes the presenters (R12). So:

1. The tick stops at the traveller's action. What the players before it did is done, and it is sent with the arrival in one update.
2. The existing second call (`PlayTheTurnLeftByTravellingAsync`) finishes the tick: it ends the turn of the traveller and of the players who hadn't played in that tick, without performing their actions, which were meant for the previous map.
3. The round is counted and the queue starts again at the party. The NPCs of the new map act from the next tick.
4. If two players take different exits in the same tick, the first in the queue wins and the other's step is discarded.
5. Every queued action is discarded, and so is one that was sent before seeing the arrival (§4.5). This isn't logged as an error.

**What each player had open.** Each row was tested by moving the party while it was open:

| # | Open | Today | With this plan |
|---|---|---|---|
| 1 | Buy, sell | Closes | The same |
| 2 | Deposit, withdraw, amount of gold | Closes | The same, and the typed amount is dropped |
| 3 | Conversation | Closes | The same |
| 4 | Loot, map board | Closes | The same |
| 5 | Stealing from an NPC | Closes | The same |
| 6 | Stealing from an ally | **Stays open**, as the ally travels too | Closes (B6) |
| 7 | Look, attack, steal and tile targeting, also under another screen | **Stays**, aiming at the coordinates of the new map | Back to the default state, without cursor (B6) |
| 8 | Character panel showing an NPC | **Keeps showing the NPC of the previous map** | Shows the hero (B6) |
| 9 | Inventory, skills, choosing an item for an ability or for another item | Stays | Closes, for the traveller too (Q21) |
| 10 | Pause menu, naming a save | Stays | The same |

**After it closes.**

1. The log says who took the party to another area, as the others didn't choose it.
2. The keys that were held are ignored until released (B7). Otherwise `S` or `D`, which move through a shop's list, become steps on the new map: a held key walked the hero 30 tiles in 3 s. The traveller is the exception when it had no screen open, so walking across a border while holding the key works as now.
3. **The others don't land next to an exit** (Q22): `World.ChangeMap` puts them on the nearest free tiles from which one step can't leave the map, by an entrance or by a border. Without such a tile it uses the nearest free one, as today, though it didn't happen in any tested arrival.

### 4.5 Actions that arrive late

Every `SubmitAction` carries the client's `Version`. The server keeps the version of the last arrival and of the last switch to turn-based, and rejects as `OutOfDate` what was chosen before either. A map id wouldn't be enough: it doesn't notice a switch, nor a party that left and came back.

### 4.6 Death and resurrection

1. Dying clears the queued action. Today it would survive and be performed after the resurrection.
2. A resurrected player comes back with at least 10 food (Q18), in both modes. It is inserted after who resurrected it, as now, so it ends a turn in that same tick, which 10 food survives. With more food it keeps what it had.
3. When every player is dead the tick stops and the clock with it.

### 4.7 When the game waits

1. In the lobby and after the game over.
2. **While no living player is connected** (Q19), in both modes: no ticks and no passed turns, also when the dead are connected and on a dedicated server with nobody. The panel says it's waiting. It resumes when the owner of a living character comes back.
3. In single player with the pause menu or the save screen open (Q9). Resuming waits a whole interval.
4. **When nobody can come back** (Q25) it keeps waiting, and the log says that saving and loading again allows choosing a living character. The text doesn't name the host, as on a dedicated server it's the console that saves. The same text serves both waits, so clients don't need to know which one it is.
5. If a tick is still waiting when the next is due, the next is dropped. There are never bursts to catch up.

### 4.8 Starting, saving and loading

1. A new game starts in continuous time (Q7).
2. A save keeps the time mode in its `WorldState`, and loading resumes in that mode (Q23), also on a dedicated server with `--load`. A game saved from the single player's pause menu in continuous time is running when loaded.
3. A game saved in turn-based time resumes in the middle of its round, on the same player's turn, as today.
4. **A save can't be started until someone chose a living character** (Q25). The lobby disables Start and says why (`SavedParty` already tells who is dead), and the server checks it again with a new `CharacterChoiceError`, as someone can leave or choose again meanwhile. Loading preselects the character played last, even dead, so choosing another is the normal step.
5. **The clock starts after every snapshot was sent**, and its first tick is a whole interval later. Preparing a game of 8 takes the server about 0.4–0.6 s and each client 0.1–0.2 s, so starting the clock first would play a tick or two before anybody sees the world. The world is also compressed once for all the players instead of once for each.

## 5. How they are decoupled

The rules know what a tick **is**. Only the server knows **when** one happens. The screens only know whether the hero can act.

| # | Layer | Knows | Doesn't know |
|---|---|---|---|
| 1 | GameRules | The two time systems, what each does with an action and with a tick | Timers, seconds, connections |
| 2 | Multiplayer | The interval, the clock, requests of each player | How a round is played |
| 3 | Application | The current mode to show it, whether the hero can act | Queues, rounds, the clock |
| 4 | Demo | Whether each conversation choice changes the world | Time systems: actions and AI don't check the mode |

### 5.1 GameRules

New types in `Engine/Time/`:

```csharp
public enum TimeMode
{
    TurnBased,
    Continuous
}

public interface TimeSystem
{
    TimeMode Mode { get; }

    /// <summary>Whether a new action replaces the one sent before, instead of waiting for its answer.</summary>
    bool ReplacesActions { get; }

    bool CanAct(World world, PlayerCharacter player);

    /// <summary>The player the game is waiting for, or null when it waits for nobody.</summary>
    PlayerCharacter GetAwaitedPlayer(World world);

    /// <summary>Plays what doesn't need time to pass.</summary>
    /// <returns>Whether anything was played.</returns>
    bool Next(World world, TurnProcessor processor, EventBag eventBag);

    /// <summary>Plays what a tick of the clock allows.</summary>
    /// <returns>Whether anything was played.</returns>
    bool Tick(World world, TurnProcessor processor, EventBag eventBag);
}
```

| # | Type | Responsibility |
|---|---|---|
| 1 | `TurnBasedTime` | `Next` is today's loop. `Tick` does nothing. `CanAct`: current player and `PlayingTurn`. |
| 2 | `ContinuousTime` | `Tick` plays the rest of the round (§4.2). `Next` only finishes a tick interrupted by travelling. `CanAct`: any living player. Nobody is awaited. |
| 3 | `TimeSystems` | The system of each mode, in a static dictionary as the leveling handlers are. The systems are stateless, so clients use them on their copy of the world. |
| 4 | `TurnProcessor` | What both share, taken out of `GameEngine`: starting, performing with validation, invalid actions and ending. Who is left after travelling is up to `ContinuousTime`. |
| 5 | `GameEngine` | Stays as the facade: `Next`, the new `Tick` and `SetTimeMode`. It delegates to the system of `World.TimeMode`. |
| 6 | `World` | Has the `TimeMode`, rotates the queue and starts the next round after travelling. |
| 7 | `TurnQueue` | `MovePlayersFirst` and `StartRound`. |
| 8 | `PlayerCharacter` | `_nextAction` already is a queue of one. It is also cleared on death, and `HasNextAction` tells the server whether it is still queued. `Resurrect` leaves at least 10 food (Q18). |
| 9 | `TimeModeChangedEvent` | The mode and who changed it. Not nullable, as every event record is tested to guard its references. The combat plan decides how the game itself is named. |
| 10 | `ConversationChoice` | `ChangesWorld`. In continuous time the screen executes the ones that don't on its own dialog, without the server (Q10). Resting already is an action of its own. |
| 11 | `ConversationChoiceExecutedEvent` | Who chose (B3). |
| 12 | `MeleeAttackAction`, `CastTileTargetAbilityAction`, `UseItemOnTileAction` | An intended target, or nobody. Invalid with `InvalidTargetResult` if who is on the tile isn't who a player aimed at (Q20). Players send it. NPCs don't need it, as they decide and act at once. |
| 13 | `TileMap`, `World.ChangeMap` | The nearest free position away from exits, for the companions (Q22). |
| 14 | Validation | Using items, targeting items with abilities and, for players, equipping require having the item (Q15), with the existing `ItemNotFoundResult`. |

`BaseCharacter`, the `CharacterAction` interface and every action's `ConsumesTurn` stay as they are: continuous time ends the turn after the action, so no action has to ask about the mode.

### 5.2 Multiplayer

| # | Type | Change |
|---|---|---|
| 1 | `Server/TickClock` (new interface) and `IntervalTickClock` | Posts ticks to the existing loop with a `PeriodicTimer`, so the rules still run on one thread. Tests use a manual clock. |
| 2 | `GameServerSettings` | `TickInterval`, whose default is the single constant of 0.5 s (Q14), and `StartingTimeMode` for new games, continuous by default (Q7). `OnlineGame` and `ApplicationScreen` pass an optional one through, as they do with discovery, so the test fixtures can ask for turn-based and keep testing turns. |
| 3 | `GameServer` | Submitting, ticks, switching and connections share one "play, reject, broadcast, finish travelling, end game" method. It has no `if` on the mode. |
| 4 | `GameServer` | **Nothing is captured or broadcast when `Next` played nothing.** Capturing costs about 20 ms, and a held key sends up to 25 actions a second. |
| 5 | `SubmitAction` | Adds the version it was chosen on (§4.5). |
| 6 | `SetTimeMode` (new message) | The mode a player wants. Any player of the game can send it, dead ones included (Q4). |
| 7 | `ActionResolved` (new message) | Tells the sender that its request left the queue, for the "queued" indicator: performed, discarded by travelling, pausing or dying. An update can't say it, as the tick may have happened before the action arrived. After each advance the server resolves who has no queued action any more, since a partial tick (§4.3, case 1) leaves some queued. |
| 8 | `ActionRejectionReason` | Adds `OutOfDate` (§4.5). The client shows no error for it. |
| 9 | `GameClient` | `IsMyTurn` asks the time system. In continuous time nothing is pending. Actions are sent at most every 50 ms, always ending with the last one, so a held key stays under the server's 50 messages a second. Repeated actions aren't dropped: the same step pressed just after a tick is a new step. It stops handling messages after a `FullSnapshot` (R14). |
| 10 | State | `TimeMode` in `WorldProgressState`, `WorldState`, `ProgressChange`, the change tracker and so the hash. Saves get it from `WorldState` (Q23). |
| 11 | `GameProtocol.Version` | Raised in P1 (the event of B3), P3 (the actions' targets) and P4 (messages and state). Older saves are refused, which is fine (Q8): no compatibility code. |
| 12 | `GameServer` | One rule, "a living player is connected", for the clock and for passing turns (Q19). |
| 13 | `Connection` | An ordered, limited outgoing queue, so the loop never waits for a client. Who goes over the limit is disconnected and gets a snapshot on reconnecting (R13). |
| 14 | `GameClient`, `WorldReplica` | A client that is behind catches up (§5.3, point 4). The newest update and every change of map are always verified. |
| 15 | `GameServer` | `SetClockPausedAsync`, for the single player's pause menu (Q9). `RootScreen` signals it as it does saving, and `OnlineGame` calls it only in single player. |

### 5.3 Application

1. `GameSession` adds `TimeMode`, `SetTimeMode` and whether an action is queued. `IsMyTurn` keeps its meaning, "whether the hero can act now", so commands and screens keep submitting as they do.
2. `LocalGameSession` and `TestGameSession` get a manual `Tick()`, so UI tests stay synchronous.
3. The dedicated server shows the mode in `status`.
4. **Catching up (R15).** In continuous time `MainScreen` applies and presents, one update after the other, until none is left or the frame's time is used up. It never applies several and presents them afterwards: the presenters crash when the world is ahead of them. An update with a newer one waiting isn't verified, unless it changes the map.

### 5.4 Combat switching, later

It only needs a caller of `GameEngine.SetTimeMode`: the server, after a tick whose events start combat. It needs no change in either system, only a name for the game in the event. What counts as combat, and when it ends, is for that plan. With R4 in mind, it should come soon after this one.

### 5.5 Alternatives considered

| # | Alternative | Why not |
|---|---|---|
| 1 | Keep `Next` and make the server submit a pass for who didn't act | Free and invalid actions keep the turn, NPCs before the players act first, and the server would own game rules |
| 2 | A second engine | Validation, deaths, travelling and turn effects would exist twice |
| 3 | A timer for each character | No shared round, so switching to turns has no clean point, and it sends many more updates |
| 4 | Resolve everything simultaneously | Every action would need conflict resolution |
| 5 | Run the timer on the clients | Each player would have a different game. The server is the authority |

## 6. Screens and input

1. **Button.** `Tab`, and a clickable button at the bottom of the character panel, with the same rules (Q5, Q24):
    1. They work on the map screen of any map, also while targeting or looking.
    2. They don't in a conversation nor in any menu, such as trading, the inventory or the pause.
    3. `MainScreen` handles the key before its presentation gate and only acts on the press, ignoring repeats until it is released.
    4. The button must not take the keyboard's focus from `MainScreen`, which is the one receiving the keys.
2. **Mode and turn.** The panel always shows the mode, also in single player. "Your turn" and "X's turn" only appear in turn-based time, with a "queued" mark in continuous time. While the game waits for a living player to connect (§4.7) it says so instead.
3. **Log.** Says who switched. "It's not your turn" can't appear in continuous time.
4. **Presentation.** In continuous time, events are presented in the frame they arrive, so input isn't blocked, and a dead spectator chains them like a living player (R10, R11). The turn-based path keeps its frames.
5. **Guards on presenting.** The `IsPresenting` checks of buying, selling, the stash and gold stop discarding input in continuous time.
6. **Open screens.** They already follow the world and keep selection and expanded groups. Travelling follows §4.4. Opening a dialog, loot, trade, stash or stealing screen cancels a queued **step**, otherwise you open it and then walk away from it. Other queued actions stay.
7. **Targeting.** The states end if the hero dies (§8) and `Esc` cancels all of them (B8). The panel follows who is under the still cursor on every update, not only when the mouse moves. A click sends who is on the tile as the intended target (Q20). Targets move every tick, which is what the pause is for.
8. **Just stepped in (Q26).** In continuous time, attacking, stealing and targeting a tile with an ability or item refuse a click when who is in the clicked cell of the screen changed less than 0.2 s before, and the log says the target moved. It is measured by screen cell, as the camera following the hero also changes what is under a still cursor. Moving the mouse onto someone doesn't count as a change. The 0.2 s is written as 40% of the default `TickInterval`: a fixed 0.2 s would make moving targets impossible to click once ticks are that fast.
9. **Consumes the turn.** Its symbol is shown in both modes, unchanged (Q16).
10. **Forced closing.** Whenever the world closes a screen or state, the held keys are ignored until released (B7). The same happens to who is taken along by a traveller, also from the map, and to everybody when switching to turn-based.
11. **Presentation data.** A `TimeModes.json` identity (name key and color) with its provider, the event's presenter, the texts in `en` and `es` (the panel has 22 characters), and the new words in the glossary. No new glyph is needed.

## 7. Risks and issues

Evidence: **Tested** was reproduced, **Measured** was timed, **Code** comes from reading it and wasn't run (§11).

### 7.1 Gameplay

| # | Risk | Severity | Evidence | Mitigation |
|---|---|---|---|---|
| R1 | **Hunger follows the clock.** Food reaches 0 in 991 ticks and the player dies at 1,091. This includes disconnected players and the characters nobody claimed in a loaded game, while somebody living plays. Raising the tick rate shortens it: at 0.25 s they die in 4.5 minutes. | High | Tested | Accepted until tuned (Q1). Resurrection is fixed by Q18, also tested. |
| R2 | **Walking is capped at the tick**: a step every 500 ms instead of every 100 ms. | Low | Measured | Accepted as the baseline (Q2). Nothing may assume 0.5 s, as it will be lowered. |
| R3 | **The party travels together.** Players are pulled out of shops, dialogs and fights, and lose their queued action. | High | Tested | Accepted (Q3), handled in §4.4 |
| R4 | **Danger doesn't wait.** One wolf kills an idle hero in 10 rounds, three in 4, and browsing a shop takes longer. | High | Tested | `Esc` and `Tab`, `Tab` while targeting (Q24), the single player's pause (Q9), combat switching later |
| R5 | **Everything counted in rounds becomes seconds.** Citizens pause 5–15 s, patrols 1.5–4 s, the crier can speak every 55 s or so in a log of 6 lines. Cooldowns and buffs aren't processed yet, but a 60-round cooldown will be 30 s. | Medium | Code | Tune after playtesting. Design future durations knowing it. |
| R19 | **Who is in a menu doesn't see a switch**, as the log and the panel are hidden there. After somebody pauses, the others can wait for a shopper who doesn't know it. | Medium | Code | Accepted (Q27): it is seen on returning to the map |
| R20 | **A held `Tab` switched 45 times in 3 s**, through the key repeat. | High | Tested | §6, point 1 |
| R21 | **Clicking a moving target.** Who steps into the tile just before the click becomes the target, and the panel still showed the bandit when the attack went to the citizen. Q20 can't catch it, as the click already names the citizen. | High | Tested | Refresh the panel and refuse the click (§6, Q26) |

### 7.2 Actions that are out of date

These need no modified client: a tick is enough time for the world to change. R6 is the whole group of out of date actions (R6.1 to R6.7).

| # | Risk | Severity | Evidence | Mitigation |
|---|---|---|---|---|
| R6.1 | `StealItemsAction.Validate` throws if the target died, which would abort the whole tick. | Critical | Tested | Return `InvalidTargetResult` when it isn't on the map |
| R6.2 | Selling to a trader who died earlier in the tick succeeds, and the items are lost. | High | Tested | Trading and resting validate that the counterpart is on the map and still serves the player. The stash validates its vault. |
| R6.3 | Looting succeeds from 20 tiles away, as when a queued step runs after opening the pile. | Medium | Tested | Validate the performer's tile |
| R6.4 | An item stolen before the tick is still used: the bread fed the victim and stayed with the thief. | Medium | Tested | Require having it (Q15). |
| R6.5 | Attacks and abilities aim at a tile, and stay valid for whoever is there. An attack that met a citizen instead of its target **made the city hostile to the party for the rest of the game**. A headstone is a valid target too. | High | Tested | Players first (Q11) and the intended target (Q20) |
| R6.6 | An action queued before dying is performed after the resurrection. | Medium | Tested | §4.6 |
| R6.7 | An action chosen on the previous map, or before a pause, runs afterwards. | High | Code | §4.5 |
| R7 | Only one action fits in the queue, so buying twice within a tick keeps only the last purchase. | Medium | Code | Accepted (Q6), with the "queued" mark on the map |
| R8 | The player order in a tick is fixed, so the same player wins every contested item, tile or exit. | Low | Code | Accepted (Q13) |

### 7.3 Performance, presentation and network

Cost of one quiet round in Lindernix, in Release on a Ryzen 5 5600X, in ms (median / 95th percentile):

| # | Players | Rules | Server capture, hash and encode | Client decode, apply and verify | Total | Allocated | Update size |
|---|---|---|---|---|---|---|---|
| 1 | 1 | 2.1 / 4.5 | 20.8 / 25.8 | 17.7 / 31.4 | 39.1 / 60.1 | 30 MiB | 3.2 KiB |
| 2 | 4 | 2.9 / 4.7 | 25.8 / 33.1 | 24.8 / 46.1 | 56.5 / 76.2 | 39 MiB | 3.2 KiB |
| 3 | 8 | 5.0 / 12.9 | 34.0 / 44.4 | 35.6 / 65.3 | 77.4 / 105.8 | 51 MiB | 3.2 KiB |
| 4 | 8, hunted by the guards | 21.7 / 29.3 | 33.8 / 54.2 | 40.4 / 59.4 | 96.7 / 119.4 | 56 MiB | 3.3 KiB |
| 5 | 8, Debug build | 15.7 / 23.0 | 39.2 / 57.6 | 43.6 / 69.3 | 101.3 / 124.0 | 51 MiB | 3.3 KiB |

The client column includes decoding, which runs on the network thread. It fits in 500 ms with room to spare, and the server would still fit at 0.25 s. The client is what limits raising the tick rate (Q2). The bandwidth is fine too: about 6.4 KiB/s for each client. The problem is where that time is spent, which is for §7.5.

| # | Risk | Severity | Evidence | Mitigation |
|---|---|---|---|---|
| R9 | **Hitches, with two causes.** In the real game with a round every 500 ms, about one frame per tick took over 25 ms (17–58 of 600). **1. Verifying on the game's thread:** applying an update takes 0.1–0.2 ms without verifying and 18 ms with it (median, single player). **2. Garbage collection:** the process allocates 60–110 MiB/s, and even without verifying some runs had 17–19 slow frames. Only removing both gave 1–2 in each of three runs. Hashing on a worker isn't enough by itself (2–22 slow frames), as capturing stays on the game's thread (6 / 12 ms with 8 players). | High | Measured | Deferred to the optimization session (§7.5) |
| R10 | **Lost keys.** Input is ignored for the frame between receiving and presenting. In the real game 1–5% of the taps were lost with a round every 500 ms, and none when idle. | High | Measured | §6, point 4. A tap shorter than a slow frame can still be lost until §7.5. |
| R11 | **A dead spectator falls behind.** Without the hero, one event is presented per frame: 45 walks took 45 frames instead of 1. A city round has 22–25 walks before counting other events, and at lower frame rates or busier rounds the backlog never empties. | High | Tested | §6, point 4 |
| R12 | **A map change followed by other events in one update crashes the presenters.** | Critical | Tested | §4.4 |
| R13 | **One slow client freezes everybody.** The server awaits each send inside its only loop. A client that stopped reading stopped the other player's world for 4.5 s in the test, until the 5 s timeout dropped it. The game's timeout is 10 s. | High | Tested | An ordered, limited outgoing queue per connection (§5.2). Messages are still serialized on the loop, as the network ids change there. |
| R14 | **Resync during ticks.** `GameClient.Update` goes on after a snapshot and can give the new world's events to screens built for the old one. | Medium | Code | Return after handling a snapshot |
| R15 | **A slow or stalled client falls behind without limit**, as it applies one update per frame and verifies each one, and then plays on an old world. Over TCP with ticks every 120 ms and four clients on one thread, they were 36 to 69 updates behind after 12 s. Being slow becomes being wrong. | Critical | Tested | Catching up (§5.3, point 4): tried, 1 to 5 behind |
| R16 | **An exception in a tick repeats every 0.5 s**, after changing part of the world without broadcasting it. | Medium | Code | Log it, broadcast what changed and switch to turn-based |
| R17 | **Explored tiles differ** when one player moves and another travels in the same tick: clients don't update the visibility of the map that was left, and visibility isn't hashed. 40 trips left 440 tiles different, with every hash matching. | Medium | Tested | Send that map's newly explored tiles with the arrival |
| R18 | **Timer jitter.** On Windows the interval was 500.1 ms on average and up to 512 ms. | None | Measured | Nothing to do |

### 7.4 Compatibility with what exists

1. **Turn-based time after using continuous time** has the players at the start of the round. The order of everybody is the same, only where the round counter increases moves. The other differences from today are the bug fixes, the validations of R6, the rules of §4.4, and Q15, Q18, Q19, Q20, Q21 and Q22, which apply to both modes.
2. **Earlier decisions.** Q2, Q6, Q13 and Q15 of [Multiplayer](Multiplayer.md) (shared queue, passing for who is away, acting outside your turn, no turn timer) now describe turn-based time only.
3. **Saves** from before this feature stop loading (Q8).
4. **AI state isn't saved**, as now. It matters no more than before.
5. **Existing tests.** With every decided rule prototyped, 10 of the involved tests need their setup changed (items not owned, traders not on the map). The container check of looting must stay before the new position check, or an 11th fails. Q19 changes `AfterEveryoneDies_TheNextGameIsANewWorld`, which is the case of Q25: its third player has to be dead as well, and a new test covers the wait.

### 7.5 Performance: now and in the optimization session

Speed isn't a goal of this feature. Correctness and reliability are. What is cheap and safe is done now, and nothing waits for a frame rate target.

Done in this feature:

1. One update per tick, and nothing captured or broadcast when nothing was played.
2. The world compressed once for all the players when a game starts.
3. A late tick is dropped, so an overloaded server slows the game down instead of piling ticks up.
4. What is about reliability although it looks like speed: the outgoing queues (R13), catching up (R15), the send rate limit and presenting in the same frame (R10, R11).

Left for the optimization session, with what was found:

1. **Verifying is most of the client's cost:** 18 ms of an update, against 0.1–0.2 ms to apply it. With 8 players capturing takes 6 / 12 ms and hashing 22 / 32 ms (median / p95).
2. **Allocations are the other cause of the hitches:** 30–56 MiB per tick between both sides, in the same process in single player and when hosting.
3. Steps 7 and 8 of [MovementPerformance](MovementPerformance.md) help, but aren't enough by themselves.
4. Hashing on a worker is safe, as a captured scope doesn't change with the world (checked over 60 rounds), but isn't enough by itself either.
5. Verifying every few ticks is cheaper and detects a desync later. It needs your approval.
6. A possible target: with a round every 500 ms, at most 1% of the frames over 25 ms in single player and hosting 8 players.
7. Raising the tick rate (Q2) depends on this session.

## 8. Bugs that exist today

All were reproduced with the code from before P1, which fixed them. They are part of P1, inside this feature (Q17), because continuous time makes them common and the later phases touch the same code.

| # | Bug | Result | Fix |
|---|---|---|---|
| B1 | A dead hero presses `L`, `T` or `F` while an ally lives, or opens the inventory or skills (`I`, `Q`) and targets a tile from there. `StartTargetCursor` looks for its position. | `KeyNotFoundException`, the game crashes | Guard those five keys as the commands are |
| B2 | The hero is killed while targeting or in a conversation. The state stays. | Clicking a target crashes the game. Choosing Trade opens a shop for a dead hero. | End those states in `OnWorldUpdated` when the hero leaves the map |
| B3 | `ConversationChoiceExecutedEventPresenter` applies every player's choice to the local dialog. | Another player's "Bye" closes your conversation. Their "Trade" opens a shop with whoever **you** are talking to, the town crier for example. | Add the performer to the event and only follow the hero's |
| B4 | The last living player disconnects while a dead one stays connected. `PassTurnsOfAwayPlayers` plays up to 1,000 rounds at once. | In the test, 48 rounds in one update, until wolves killed the absent player: game over | The game waits and says so (Q19), and a save needs someone with a living character to start (Q25). Tried: 0 rounds. |
| B5 | Everybody dies on a map without NPCs. `InhabitantInfoScreen.UpdateTurn` reads the current character of an empty queue. | `ArgumentOutOfRangeException`, the game crashes | Don't show a turn once every player is dead |
| B6 | The party travels while targeting, looking at an NPC or stealing from an ally. | They stay, on the new map's coordinates or showing who was left behind | §4.4, rows 6–8 |
| B7 | A screen is closed by the world while a key is held. | The key becomes movement: 30 tiles in 3 s | Ignore held keys until released. Tried in the real game: 0 tiles, and pressing again walks normally. |
| B8 | `Esc` while targeting an attack, or a tile with an ability or item. | Nothing happens. An ability or item can only be left by clicking, which uses it. | `Esc` cancels, as when looking or stealing |

## 9. Implementation phases and tests

Each phase leaves the game working. Continuous time can't be turned on until P5. I stop after each phase, so you can run the full suite and commit. Only the involved tests are run in each one.

How each phase is checked, from P4 on:

1. On the current tree only. Regressions against a clean tree or an older version are left to you.
2. Once: no repeated runs of the tests or of the game to verify or to look for flakiness.
3. Randomized checks play about 5 games.

| # | Phase | Contents | Tests |
|---|---|---|---|
| P1 | Existing bugs | B1–B8 with the waiting and lobby rules of Q25, the event's performer, protocol version. Saves stop loading from this phase on. | Application and Multiplayer: each fails against the old code. Q25 from saving while waiting to playing the loaded game. |
| P2 | Separate the systems | `TimeSystem`, `TurnProcessor`, `TurnBasedTime`, facade. No behavior change. | The existing engine, queue and game server tests, unchanged |
| P3 | Rules | `ContinuousTime`, rotation, switching, travelling and landing, death and resurrection, intended targets with their senders, R6 and ownership validations, `ChangesWorld` | GameRules and Demo: the rules below, and the setups of §7.4 |
| P4 | Server and protocol | Clock, waiting and pause, requests, versions, messages, state, starting and saved mode, outgoing queues, catching up in the client, R14, R16, R17 | Multiplayer and Server with a manual clock, no sleeps: sync and visibility after ticks, switches, travel, reconnection, saving and loading in each mode, a client that stops reading, and one that falls behind |
| P5 | Screens | §6, catching up in `MainScreen`, the screens and log of §4.4, identities, texts, glossary | Application headless: input during ticks, every row of the table of §4.4 in both modes, a held `Tab`, targeting and Q26 with a moving camera, spectating, texts, and the soak test of §11 with bursts of updates |
| P6 | Validation and docs | Hidden window: single player, then a host and a TCP guest with held keys, travelling while the other shops, saving and loading in both modes, `Tab` after clicking the button. Full window only for the button and labels. Update Architecture and Testing. | One short run over TCP, checked for sync and for clients falling behind. Longer ones and several PCs are left to you, as the full suite. |

Why this order:

1. The bugs go first, so everything after builds on correct behavior.
2. The separation is proven by the unchanged tests before any new rule exists.
3. The server comes before the screens that depend on it. Until P5 is finished, games start in turn-based time. P5 turns on Q7.

Rules the tests of P3 must pin:

1. Each living player ends exactly one turn per tick, with or without an action.
2. Free, invalid and missing actions all end the turn.
3. No NPC acts twice in a round, whenever the mode is switched.
4. Switching to turn-based plays no NPC, also right after the tick that finished a partial round and before the first tick of a game.
5. The players act before the NPCs at a round boundary, and the cyclic order doesn't change.
6. Travelling takes every living player and ends the remaining players' turns once, without their actions.
7. A death clears the queued action, and the death of every player stops the tick.
8. Turn-based time gives the same turns, events and state as before.
9. An action that became invalid before being performed isn't performed, costs nothing but the turn, and is reported to its player.
10. An action chosen before an arrival or a switch to turn-based is never performed.
11. The players stay contiguous in the queue through deaths, resurrections and travels, which the rotation relies on.
12. A resurrected player has at least 10 food and survives the tick it came back in, in both modes.
13. An attack, ability or item on a tile is invalid when the intended target isn't there, a headstone in its place included.
14. No companion lands one step from an entrance or an open border while there is another tile.

Checklist:

1. [x] P1 Existing bugs (finished, the full suite passed)
2. [x] P2 Separate the systems (finished, the full suite passed)
3. [x] P3 Rules (finished, the full suite passed)
4. [x] P4 Server and protocol (finished, the full suite passed)
5. [x] P5 Screens (finished, the full suite passed)
6. [x] P6 Validation and docs (finished, tested manually)

### 9.1 P1 as implemented

What differs from the description above or completes it:

1. **B3** also ignores the hero's own choice if its answer arrives when the hero already talks to someone else.
2. **B4:** the log doesn't say "passes its turns" about who leaves a game that waits, nor does the dedicated server's console promise it.
3. **B7:** until the held keys are released the other keys are ignored on the map too, as the repeats can't be told apart from them in the same frame. Answering join requests still works.
4. **B7** also covers a resync, which closes whatever was open.
5. **Left for later, as planned:** closing the inventory and skills on travel (Q21) and the log saying who took the party (P5), and ignoring held keys when switching to turn-based (P4 and P5).
6. **Checked:** every fix was broken on purpose and a test caught it. The real game was run with the hidden window, as host and TCP guest, through B1, B3, B4, B6, B7, B8 and the route of Q25.

### 9.2 P2 as implemented

1. `GameEngine` is the facade. `TurnBasedTime` has the loop and `TurnProcessor` its steps, in `GameRules/Engine/Time/`.
2. `GameServer`, `GameClient` and `LocalGameSession` ask the time system instead of looking at turns. The only one outside GameRules that still reads the current character is the label of the panel, which changes in P5.
3. `TimeMode` only has `TurnBased` and `World.TimeMode` can't change yet. P3 adds `Continuous` and the switch, P4 its sync and saving.
4. `GameEngine.Next` already returns whether anything was played. The server starts using it in P4.
5. **Checked:** the existing tests passed without changing any. The builds from before and after P2 were also compared with their randomness seeded: 500 engine games (events, states, invalid actions, logs) and 90 games through the server (every message from the game start, states, who can act) were identical byte by byte, and reordering one line of `TurnProcessor` was detected.

### 9.3 P3 as implemented

What completes the description or differs from it:

1. **Aiming at nobody is also a target** (Q20). A player who clicks an empty tile with Spark or a wand doesn't hit whoever steps on it before the action runs. Only NPCs can leave the target out.
2. **The stash** also refuses who the city wants when the action is performed, as its screen already did.
3. **Using an item on another** requires having both (Q15).
4. **An interrupted tick needs no extra state:** the turns left are started when travelling interrupts it, and `Next` ends them.
5. **`SetTimeMode`** finishes what travelling left before switching, with the system that started it.
6. **The protocol is 5**, so saves from before P3 don't load.
7. **Left for later, as planned:** capturing and syncing the mode, and rejecting the actions that arrive late (the rest of rule 10) (P4). The event's presenter, the identity and using `ChangesWorld` (P5). Architecture §9.2 (10) was already updated here.
8. **Existing tests:** 15 needed their setup changed and none its assertions: the 10 of §7.4 and 5 whose player attacked without naming the target (point 1).
9. **Checked:** 61 rules were broken on purpose and a test caught each. 10,000 random games and three soak runs of 8 generated worlds, with the real AI, found no broken invariant. With the decided rules switched off in a copy, 500 engine games were identical to the code from before P3, and so were the states and replies of 90 games through the server. The real game was run with the hidden window: waiting, travelling and attacking.

### 9.4 P4 as implemented

What completes the description or differs from it:

1. **`TimeSystem.UsesClock`** lets the server run the clock without an `if` on the mode.
2. **R17:** the update also carries what was visible, and also when a player dies, as who walked and died in one tick explored tiles that the others can't compute.
3. **An action that arrives after its player died** in continuous time is `OutOfDate`, so "It's not your turn" can't appear there.
4. **A failed tick (R16)** gives up the turn of the NPC that failed and plays until a player is awaited. Nobody chose that switch, so it has no event: P5 has to tell it from the mode.
5. **`ActionResolved`** is sent in both modes.
6. **An update is only left unverified** while a clock ticks (R15). Turn-based time verifies each one, as before.
7. **The outgoing queue** holds 4 MiB for each connection.
8. **The protocol is 6**, so saves from before P4 don't load.
9. **Left for P5, as planned:** starting in continuous time (Q7), the members of `GameSession` and the manual ticks of the local ones, the presenter, and the loop that catches up in `MainScreen`. The pause of the single player is already connected.
10. **Existing tests:** two changed. The pinned digest of the hash, as the mode is hashed now (without that field it gives the previous digest), and the light update test, which now also accepts `ActionResolved`.

### 9.5 P5 as implemented

What completes the description or differs from it:

1. **The panel** has the mode in its color, with the button `[Tab] Switch time` below and the turn, waiting or queued line above.
2. **A refused click (Q26) keeps targeting**, to click again. Someone leaving the cell refuses it too.
3. **A queued step is cancelled by passing**, which in a tick is the same as doing nothing, so it needed no message. For that reason a queued pass isn't shown as queued.
4. **A switch nobody chose** (a failed tick) is told as "The game changed to turn-based time".
5. **Texts that promised passed turns:** who leaves in continuous time "does nothing until they come back", and so say the lobby of a save and the dedicated server's console, for both modes.
6. **A `Tab` held from a menu** has to be pressed again on the map, as menus use it too.
7. **Existing tests:** the ones about turns now ask for turn-based time (Q7). Their assertions didn't change.
8. **Checked:** the rows of §4.4 in both modes, 5 random games with bursts of updates, and one run of the real game with the hidden window, in Spanish.

### 9.6 P6 as done

1. **Real game, hidden window, a host and a TCP guest:** one run of under a minute, with 14 checks. Ticks with nobody behind, a held key, a shop and the gold field through ticks, travelling while the host shops, a click on the button through the mouse routing of SadConsole, `Tab` after it, the same world on both sides and saving and loading in both modes. The single player's run was in P5.
2. **Full window:** one short look at the button and labels.
3. **Found and fixed:** after zooming, who is under a still mouse and who just stepped in were looked up in the cells of the old zoom, which named the wrong tile.
4. **R9 is confirmed, for §7.5:** 8 of 223 frames took over 25 ms (81 ms at most) in 4 seconds with 8 ticks, about a hitch per tick. It was a Debug build with the server and both clients in one process.
5. **Docs:** Architecture has continuous time in §2.4. The test counts and coverage of Testing weren't updated, as they come from full runs.
6. **Not tested:** several PCs, long sessions, many players at once in the real game and how it feels to play.

### 9.7 Manual test

| # | Where | Do | Expect |
|---|---|---|---|
| M1 | Single player | Start a new game and stand still | "Continuous time". NPCs move and the food goes down |
| M2 | Single player | Hold a direction | Two steps per second and "Action queued" |
| M3 | Single player | Press and hold `Tab`, then click the button | One switch each. The keys still work after the click |
| M4 | Single player | Open the pause menu and save, in each mode, and load both | The menu stops time. Each save resumes in its mode |
| M5 | Single player | Talk, trade, and use the stash while time passes | Pages change at once. Selections and what you type survive the ticks |
| M6 | Single player | Target a moving NPC, also after zooming | The panel follows it. A click just after it moved says "The target moved" |
| M7 | Single player | Fight, and pause in the middle with `Tab` | Nothing queued is performed and no NPC gets a free move |
| M8 | Several PCs | Somebody switches while another walks and a third shops | Everybody changes and the log says who, seen on leaving the shop |
| M9 | Several PCs | Somebody takes an exit and a border while the others shop, target, type gold or hold keys | All travel, what was open closes, nobody walks by itself nor lands next to an exit |
| M10 | Several PCs | The host opens the pause menu | Time keeps passing |
| M11 | Several PCs | Die, watch, and get resurrected | The view keeps up. Back with 1 HP and at least 10 food |
| M12 | Several PCs | The last living player disconnects, then comes back | "Waiting for players", then it goes on |
| M13 | Several PCs | Save while only the dead are connected and load it | It doesn't start until someone chose a living character |
| M14 | Several PCs | Unplug or suspend a guest, then rejoin | The others don't freeze. It comes back in sync |
| M15 | Several PCs | Play 10 minutes or more on a slower PC | It doesn't fall behind. A hitch per tick is known (R9) |
| M16 | Dedicated server | `status`, `save`, and restart with `--load` and the save's name, in each mode | The mode is shown and resumed |

## 10. Decisions

### 10.1 Taken

| # | Topic | Decision | Where |
|---|---|---|---|
| Q1 | Hunger | Unchanged, the same rounds in both modes. Tuned later. | R1 |
| Q2 | Speed | 0.5 s as the baseline, faster in the future. Slow actions such as walking aren't compensated. | R2 |
| Q3 | Exits | The players go automatically with who travels. Shops and conversations close, reflecting the new place. | §4.4 |
| Q4 | Who switches | Any player, in both directions. | §5.2 |
| Q5 | Key | `Tab`, only on the map. Not inside menus such as trading. | §6 |
| Q6 | Second action | Replaces the first. Only one is queued. | R7 |
| Q7 | New games | Start in continuous time. | §5.2 |
| Q8 | Old saves | Not supported. They will be deleted. | §5.2 |
| Q9 | Pause menu | Pauses continuous time only in single player, naming a save included. | §4.7 |
| Q10 | Dialog choices | The ones that only change the screen are immediate and local. The rest wait for the tick. | §5.1 |
| Q11 | Reliable actions | Players are resolved before NPCs. An action that is invalid when performed is invalid. | §4.2 |
| Q12 | Queue when pausing | Discarded. | §4.3 |
| Q13 | Order among players | The turn queue's. | §4.2 |
| Q14 | Interval | One constant, the default of `GameServerSettings`. | §5.2 |
| Q15 | Having the item | Required to use it, to target it with abilities, and for players to equip it. | §5.1 |
| Q16 | Turn symbol | Shown in both modes. | §6 |
| Q17 | Existing bugs | Fixed inside this feature, as its first phase. | §8, §9 |
| Q18 | Starved and resurrected | Comes back with at least 10 food, in both modes. | §4.6 |
| Q19 | No living player connected | The game waits, in both modes. | §4.7 |
| Q20 | Someone else on the targeted tile | The action is invalid. | §5.1 |
| Q21 | Inventory and skills on travel | They close. | §4.4 |
| Q22 | Landing | Companions don't land next to an exit, in both modes. | §4.4 |
| Q23 | Loaded games | The time mode is saved and resumed. | §4.8 |
| Q24 | `Tab` on the map | Works while targeting and looking, not in conversations. | §6 |
| Q25 | A wait nobody can end | A save needs a living character chosen to start. During the game it waits and says to save and load again. | §4.7, §4.8 |
| Q26 | Who steps in just before a click | If the occupant changed less than 0.2 s before, nothing is sent and the log says so. | §6 |
| Q27 | A switch while in a menu | It is seen on returning to the map. | R19 |
| Q28 | Performance | As fast as is reasonable without risking correctness or reliability. Optimizing is another session. | §7.5 |

### 10.2 How they were understood

Say so if any of these is wrong:

1. **"Overworld"** in Q5 is the screen with the map, on every map: city, forests, caverns and castle.
2. **Travelling** takes disconnected players too and leaves the dead at their headstones, as today. Someone has to go back to resurrect them.
3. **Q10** only applies to continuous time. In turn-based time changing page still waits for the turn, as today.
4. **Q12** includes actions that were on their way when somebody paused.
5. **The travel rules for screens** also apply to turn-based time, where the same problems exist.
6. **Q22** counts open borders as exits, as one step out of them leaves the map too. They are the worst case: with 4 or more players every border arrival left somebody one step from leaving.
7. **Q17** covers B8, found afterwards.
8. **Q28** still includes what keeps a slow game correct: a client that catches up and a server that doesn't wait for a slow client.

## 11. How this was checked

This is how the plan was checked before implementing it, and what was true then. What each phase checked is in §9.

Everything ran on a temporary copy of the project, outside the repository.

1. **Code read:** the engine, queue, actions, AI, game server and client, sync, sessions, main screens and states, and the event presentation. Not every screen, writer and presenter was read.
2. **Probes:** headless tests reproduced B1–B6, B8 and each risk marked Tested. B7, its fix and R20 were tried in the real game with the hidden window.
3. **Algorithm:** a prototype of §4.2–§4.4 was fuzzed with 3,000 random games: 89,181 ticks, 45,852 switches and 5,584 map changes, with no repeated or skipped turn and no NPC move when switching to turn-based. Deaths were included, resurrections weren't. The 73 existing engine, queue and world tests passed with the prototype in place.
4. **Costs:** rounds in a generated Lindernix, 200 samples after 60 of warm-up.
5. **Real game:** two runs with the hidden window, with a pass submitted every 500 ms to imitate ticks. This is an approximation: the continuous system itself has never run in the real game.
6. **Travelling:** every row of §4.4 was tested, 969 trips of a party of 8 through the exits and borders of 3 generated worlds were presented without errors, 40 trips were synced to a client copy, and arrivals were measured in 6 worlds for parties of 2, 4 and 8.
7. **Q15:** the rule was tried on the involved test classes: 4 tests fail, all from their setup.
8. **The decisions together:** Q15 and Q18–Q22 and the validations of R6 were prototyped and the involved tests run (§7.4). The mode of Q23 was round-tripped through a compressed snapshot, whose `WorldState` is also what saves write. Landing was measured through every entrance and sampled borders of 2 worlds for parties of 2, 4 and 8: no companion next to an exit, none cut off, at most 6 steps from the traveller.
9. **Soak test:** that prototype ran 8 seeds through its tick algorithm and the real change tracker, serializer, client copy and screens, with random actions, keys and clicks: 3,379 ticks, 3,063 turns, 272 switches, 175 travels, 216 deaths and 123 resurrections, with no hash mismatch. The only exception came from a test-only enchantment picked by the world generator inside the test assembly. Three more seeds delivered updates in bursts, applying and presenting one after the other: no failure. Applying a burst before presenting it crashed two of two.
10. **Server loop:** the prototype ran in the real `GameServer` over TCP on this machine, with a 120 ms clock, 4 clients, random steps, saves and reconnections. It found R15. With catching up, 6 of 6 runs ended in sync with every save keeping its mode. R13 was reproduced the same way.
11. **Q25:** saving while waiting, loading, being refused with the dead character, choosing the living one and playing was run in both time modes, hosted and dedicated.
12. **Not tested:** connections between computers, sessions of hours, the button, Q26, and how any of this feels to play.
