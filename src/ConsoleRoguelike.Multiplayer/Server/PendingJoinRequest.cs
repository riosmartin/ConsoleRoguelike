using ConsoleRoguelike.Networking.Server;

namespace ConsoleRoguelike.Multiplayer.Server;

/// <summary>
/// A player waiting for the host to accept, reject or ban it.
/// </summary>
public class PendingJoinRequest
{
    public JoinRequest Request { get; }
    public TaskCompletionSource<JoinDecision> Decision { get; } = new TaskCompletionSource<JoinDecision>(TaskCreationOptions.RunContinuationsAsynchronously);

    public PendingJoinRequest(JoinRequest request)
    {
        Request = request ?? throw new ArgumentNullException(nameof(request));
    }
}
