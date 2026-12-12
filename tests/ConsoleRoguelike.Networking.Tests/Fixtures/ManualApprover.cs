using System.Threading.Channels;

namespace ConsoleRoguelike.Networking.Tests.Fixtures;

/// <summary>
/// A join request waiting for the test to decide it, as the host would.
/// </summary>
public record PendingJoin(JoinRequest Request, TaskCompletionSource<JoinDecision> Decision, CancellationToken CancellationToken);

/// <summary>
/// Lets the test decide each join request whenever it wants.
/// </summary>
public class ManualApprover : JoinApprover
{
    private readonly Channel<PendingJoin> _requests = Channel.CreateUnbounded<PendingJoin>();

    public int RequestCount { get; private set; }

    public Task<JoinDecision> DecideAsync(JoinRequest request, CancellationToken cancellationToken)
    {
        RequestCount++;
        TaskCompletionSource<JoinDecision> decision = new TaskCompletionSource<JoinDecision>(TaskCreationOptions.RunContinuationsAsynchronously);
        cancellationToken.Register(() => decision.TrySetCanceled());
        _requests.Writer.TryWrite(new PendingJoin(request, decision, cancellationToken));
        return decision.Task;
    }

    public async Task<PendingJoin> NextRequestAsync()
    {
        return await _requests.Reader.ReadAsync().AsTask().WaitAsync(Inbox<object>.Timeout);
    }
}
