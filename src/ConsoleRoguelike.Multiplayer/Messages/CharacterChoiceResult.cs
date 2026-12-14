namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// The server's answer to a character created or selected by the player, or (with <see cref="RequestId"/> 0) why the game couldn't start.
/// </summary>
/// <param name="Error">Null when it was accepted.</param>
public record CharacterChoiceResult(int RequestId, CharacterChoiceError? Error);
