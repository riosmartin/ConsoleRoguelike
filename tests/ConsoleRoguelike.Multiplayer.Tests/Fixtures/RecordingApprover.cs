using ConsoleRoguelike.Networking.Messages;
using ConsoleRoguelike.Networking.Server;

namespace ConsoleRoguelike.Multiplayer.Tests.Fixtures;

/// <summary>
/// The host's decision on join requests, as the test sets it, keeping every request it was asked about.
/// </summary>
public class RecordingApprover : JoinApprover
{
    private readonly List<JoinRequest> _requests = new List<JoinRequest>();

    public bool Accepts { get; set; } = true;

    public IReadOnlyList<JoinRequest> Requests
    {
        get { lock (_requests) return _requests.ToList(); }
    }

    public Task<JoinDecision> DecideAsync(JoinRequest request, CancellationToken cancellationToken)
    {
        lock (_requests)
        {
            _requests.Add(request);
        }

        //The server chooses the player id: the host only accepts or rejects.
        return Task.FromResult(Accepts ? JoinDecision.Accept(0) : JoinDecision.Reject(RejectionReason.Declined));
    }
}
