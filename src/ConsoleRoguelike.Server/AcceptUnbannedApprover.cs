using ConsoleRoguelike.Multiplayer.Server;
using ConsoleRoguelike.Networking.Messages;
using ConsoleRoguelike.Networking.Server;

namespace ConsoleRoguelike.Server;

/// <summary>
/// Lets everyone join without asking, except the banned addresses (<c>--accept-all</c>).
/// </summary>
public class AcceptUnbannedApprover : JoinApprover
{
    private readonly BanList _bans;

    public AcceptUnbannedApprover(BanList bans)
    {
        _bans = bans ?? throw new ArgumentNullException(nameof(bans));
    }

    public Task<JoinDecision> DecideAsync(JoinRequest request, CancellationToken cancellationToken)
    {
        return Task.FromResult(_bans.Contains(request.RemoteAddress) ? JoinDecision.Reject(RejectionReason.Banned) : JoinDecision.Accept(0));
    }
}
