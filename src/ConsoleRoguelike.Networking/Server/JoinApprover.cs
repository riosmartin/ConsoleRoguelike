namespace ConsoleRoguelike.Networking.Server;

/// <summary>
/// Decides who joins, and as which player: the game (and through it, the host) after the server checked protocol, build and name.
/// It may take as long as it needs; the token is cancelled if the client leaves or the server stops meanwhile.
/// </summary>
public interface JoinApprover
{
    Task<JoinDecision> DecideAsync(JoinRequest request, CancellationToken cancellationToken);
}
