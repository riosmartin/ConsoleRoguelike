namespace ConsoleRoguelike.Networking.Server;

/// <summary>
/// Accepts every client, as players 1, 2, 3...
/// </summary>
public class AcceptEveryoneApprover : JoinApprover
{
    private int _lastPlayerId;

    public Task<JoinDecision> DecideAsync(JoinRequest request, CancellationToken cancellationToken)
    {
        return Task.FromResult(JoinDecision.Accept(Interlocked.Increment(ref _lastPlayerId)));
    }
}
