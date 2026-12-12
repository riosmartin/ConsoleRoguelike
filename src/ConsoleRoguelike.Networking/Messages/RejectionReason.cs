namespace ConsoleRoguelike.Networking.Messages;

public enum RejectionReason
{
    DifferentProtocol,
    DifferentBuild,
    InvalidName,
    NameInUse,
    GameFull,
    GameAlreadyStarted,
    Declined,
    Banned,
}
