namespace ConsoleRoguelike.Multiplayer.Saves;

/// <summary>
/// A save that can't be written or read. The message is for the logs and the dedicated server: what the players read depends on <see cref="Error"/>.
/// </summary>
public class SaveGameException : Exception
{
    public SaveGameError Error { get; }

    public SaveGameException(SaveGameError error, string message, Exception innerException = null) : base(message, innerException)
    {
        Error = error;
    }
}
