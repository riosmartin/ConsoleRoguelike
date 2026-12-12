using ConsoleRoguelike.Networking.Messages;
using ConsoleRoguelike.Networking.Server;

namespace ConsoleRoguelike.Multiplayer.Server;

/// <summary>
/// The host's side of joining: requests from banned addresses are rejected at once, and the others wait in <see cref="Pending"/>
/// until the host accepts, rejects or bans them (banning also rejects every other request from that address).
/// A request whose player leaves meanwhile disappears. Thread safe: requests arrive on network threads, decisions come from the UI.
/// </summary>
public class HostJoinRequests : JoinApprover
{
    private readonly object _lock = new object();
    private readonly List<PendingJoinRequest> _pending = new List<PendingJoinRequest>();

    public BanList Bans { get; }

    public HostJoinRequests(BanList bans)
    {
        Bans = bans ?? throw new ArgumentNullException(nameof(bans));
    }

    public IReadOnlyList<PendingJoinRequest> Pending
    {
        get { lock (_lock) return _pending.ToList(); }
    }

    public Task<JoinDecision> DecideAsync(JoinRequest request, CancellationToken cancellationToken)
    {
        if (Bans.Contains(request.RemoteAddress))
            return Task.FromResult(JoinDecision.Reject(RejectionReason.Banned));

        PendingJoinRequest pending = new PendingJoinRequest(request);
        lock (_lock)
        {
            _pending.Add(pending);
        }
        cancellationToken.Register(() => Decide(pending, null));
        return pending.Decision.Task;
    }

    public void Accept(PendingJoinRequest request)
    {
        Decide(request, JoinDecision.Accept(0));
    }

    public void Reject(PendingJoinRequest request)
    {
        Decide(request, JoinDecision.Reject(RejectionReason.Declined));
    }

    public void Ban(PendingJoinRequest request)
    {
        Bans.Ban(request.Request.RemoteAddress);
        foreach (PendingJoinRequest sameAddress in Pending.Where(x => x.Request.RemoteAddress == request.Request.RemoteAddress))
        {
            Decide(sameAddress, JoinDecision.Reject(RejectionReason.Banned));
        }
    }

    private void Decide(PendingJoinRequest request, JoinDecision decision)
    {
        lock (_lock)
        {
            _pending.Remove(request);
        }

        if (decision is null)
            request.Decision.TrySetCanceled();
        else
            request.Decision.TrySetResult(decision);
    }
}
