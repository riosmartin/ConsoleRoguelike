namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// Why the server didn't accept a character, or couldn't start the game with the chosen ones. Each player's game has its own text for it.
/// </summary>
public enum CharacterChoiceError
{
    /// <summary>Someone has no character, or a guest isn't ready.</summary>
    PlayersNotReady,

    /// <summary>Characters are only created for new worlds.</summary>
    NotANewWorld,

    /// <summary>The name, the points spent or the equipment bought break the rules.</summary>
    InvalidCharacter,

    /// <summary>Characters are only selected in the lobby of a saved game.</summary>
    NotASavedGame,

    /// <summary>The character doesn't exist, or another player has it.</summary>
    CharacterUnavailable,

    /// <summary>Creating the world failed.</summary>
    WorldNotCreated,

    /// <summary>Nobody in the lobby of a saved game has a living character, so nobody could play it.</summary>
    NoLivingCharacter,
}
