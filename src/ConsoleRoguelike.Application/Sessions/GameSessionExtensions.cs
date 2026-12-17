using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Engine.Time;

namespace ConsoleRoguelike.Application.Sessions;

public static class GameSessionExtensions
{
    /// <summary>
    /// Whether every living player is away, so the game waits for one of them to come back.
    /// </summary>
    public static bool IsWaitingForLivingPlayers(this GameSession session)
    {
        List<PlayerCharacter> livingPlayers = session.World.Players.Where(x => !x.IsDead).ToList();
        return livingPlayers.Any() && livingPlayers.All(session.IsAway);
    }

    public static bool IsContinuous(this GameSession session)
    {
        return session.TimeMode is TimeMode.Continuous;
    }

    /// <summary>
    /// Whether the player has to be shown that an action waits for the tick. Passing doesn't count: it is the same as doing nothing.
    /// </summary>
    public static bool IsActionQueued(this GameSession session)
    {
        return session.QueuedAction is not null and not PassAction;
    }

    /// <summary>
    /// Replaces a queued step by doing nothing, as when something opens that the hero would walk away from. Other queued actions stay.
    /// </summary>
    public static void CancelQueuedStep(this GameSession session)
    {
        if (session.QueuedAction is WalkAction)
            session.SubmitAction(new PassAction());
    }
}
