using ConsoleRoguelike.Networking.Messages;

namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// The reasons of the <see cref="Disconnect"/>s players are told about. They travel as they are, which also makes them readable in the logs,
/// and each player's game recognizes them to show its own text.
/// </summary>
public static class DisconnectReasons
{
    public const string HostLeft = "The host left";
    public const string ServerStopped = "The server stopped";
    public const string ServerShuttingDown = "The server is shutting down";
    public const string PlaceTaken = "Someone took the name or the last place first";
    public const string AlreadyPlaying = "That player is already playing";
    public const string NotInSavedGame = "You aren't one of the saved game's players";
}
