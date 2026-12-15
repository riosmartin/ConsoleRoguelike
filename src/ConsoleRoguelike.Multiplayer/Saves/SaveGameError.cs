namespace ConsoleRoguelike.Multiplayer.Saves;

/// <summary>
/// Why a save can't be written or read. Each player's game has its own text for it.
/// </summary>
public enum SaveGameError
{
    NameMissing,
    NameTooLong,
    NameWithInvalidCharacters,

    /// <summary>The system doesn't allow files with that name.</summary>
    NameReserved,
    NameInUse,
    NotWritable,

    /// <summary>The file is broken, or isn't a save.</summary>
    NotReadable,
    NotFound,
    AnotherVersion,

    /// <summary>The save is fine, but its world has something this build doesn't.</summary>
    WorldNotRestorable,
    NotTheHost,
    NoGame,
}
