using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Networking.Connections;

namespace ConsoleRoguelike.Application.Sessions;

/// <summary>
/// The game being played, as the screens see it: the world they show, the hero played on this machine, a way to send its actions,
/// and the turns played since the last update. The screens never call the engine or queue actions on the hero directly,
/// so the game can be played by a local engine or through a server.
/// </summary>
public interface GameSession
{
    public delegate void OnInvalidActionResultNotification(CharacterAction action, ActionResult actionResult);
    public delegate void OnActionRefusedNotification();
    public delegate void OnWorldReplacedNotification();
    public delegate void OnPlayerConnectionNotification(PlayerCharacter player, bool connected);
    public delegate void OnDisconnectedNotification(ConnectionClosure closure);

    /// <summary>
    /// Raised when an action of the <see cref="Hero"/> turns out to be invalid and isn't performed.
    /// </summary>
    event OnInvalidActionResultNotification OnInvalidActionResult;

    /// <summary>
    /// Raised when an action is submitted outside the hero's turn (or while another one waits for an answer): it isn't sent.
    /// </summary>
    event OnActionRefusedNotification OnActionRefused;

    /// <summary>
    /// Raised when the whole world was replaced (a resync): every screen has to be built again for the new <see cref="World"/>.
    /// </summary>
    event OnWorldReplacedNotification OnWorldReplaced;

    /// <summary>
    /// Raised when another player leaves the game or comes back.
    /// </summary>
    event OnPlayerConnectionNotification OnPlayerConnectionChanged;

    /// <summary>
    /// Raised when the connection with the game is lost, for example because the host left.
    /// </summary>
    event OnDisconnectedNotification OnDisconnected;

    World World { get; }

    /// <summary>
    /// The player character controlled on this machine. The world may have other players.
    /// </summary>
    PlayerCharacter Hero { get; }

    /// <summary>
    /// How time passes in the game.
    /// </summary>
    TimeMode TimeMode { get; }

    /// <summary>
    /// The hero's last action while it waits for the tick, or null. Only in continuous time.
    /// </summary>
    CharacterAction QueuedAction { get; }

    /// <summary>
    /// Whether the hero can act now.
    /// </summary>
    bool IsMyTurn { get; }

    /// <summary>
    /// Whether the player's connection is lost: its character passes its turns or does nothing on the ticks, unless the game waits
    /// (<see cref="GameSessionExtensions.IsWaitingForLivingPlayers"/>).
    /// </summary>
    bool IsAway(PlayerCharacter player);

    /// <summary>
    /// Plays or receives the turns that can be played until the hero has to choose an action, and adds their events to the bag.
    /// </summary>
    /// <returns>Whether the world may have changed, even with no events (another player passing, for example).</returns>
    bool Update(EventBag eventBag);

    /// <summary>
    /// Sends the action the hero will perform, if it is its turn. It is performed on a following <see cref="Update"/>.
    /// </summary>
    void SubmitAction(CharacterAction action);

    /// <summary>
    /// Asks for time to pass this way. The world has the mode on a following <see cref="Update"/>.
    /// </summary>
    void SetTimeMode(TimeMode timeMode);

    /// <summary>
    /// Asks for continuous time to pass at this speed. The world has it on a following <see cref="Update"/>.
    /// </summary>
    void SetSpeed(int speed);

    /// <summary>
    /// Tells whether something that takes time is being presented, so the clock of continuous time waits for it.
    /// </summary>
    void SetPresenting(bool presenting);
}
