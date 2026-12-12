using ConsoleRoguelike.Networking.Messages;

namespace ConsoleRoguelike.Networking.Server;

/// <summary>
/// Whether a client joins, as which player, or why not.
/// </summary>
public record JoinDecision(bool Accepted, int PlayerId, RejectionReason RejectionReason)
{
    public static JoinDecision Accept(int playerId)
    {
        return new JoinDecision(true, playerId, default);
    }

    public static JoinDecision Reject(RejectionReason reason)
    {
        return new JoinDecision(false, 0, reason);
    }
}
