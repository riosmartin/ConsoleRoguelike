using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Engine.Time;

/// <summary>
/// How time passes: who can act, who is waited for, and when turns are played. It keeps no state, so a client can ask it about its
/// copy of the world.
/// </summary>
public interface TimeSystem
{
    public TimeMode Mode { get; }

    /// <summary>
    /// Whether a new action replaces the one sent before, instead of waiting for its answer.
    /// </summary>
    public bool ReplacesActions { get; }

    /// <summary>
    /// Whether a clock has to tick for time to pass.
    /// </summary>
    public bool UsesClock { get; }

    public bool CanAct(World world, PlayerCharacter player);

    /// <summary>
    /// The player the game is waiting for, or null when it waits for nobody.
    /// </summary>
    public PlayerCharacter GetAwaitedPlayer(World world);

    /// <summary>
    /// Prepares the world when time starts passing this way, between two turns or ticks. It plays nothing.
    /// </summary>
    public void Enter(World world);

    /// <summary>
    /// Plays what doesn't need time to pass.
    /// </summary>
    /// <returns>Whether anything was played.</returns>
    public bool Next(World world, TurnProcessor processor, EventBag eventBag);

    /// <summary>
    /// Plays what a tick of the clock allows.
    /// </summary>
    /// <returns>Whether anything was played.</returns>
    public bool Tick(World world, TurnProcessor processor, EventBag eventBag);
}
