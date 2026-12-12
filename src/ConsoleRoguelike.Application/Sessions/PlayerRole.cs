namespace ConsoleRoguelike.Application.Sessions;

/// <summary>
/// How this player takes part in the game, which decides what leaving does and which menus it gets.
/// </summary>
public enum PlayerRole
{
    /// <summary>Alone, with a server only this process can reach.</summary>
    SinglePlayer,

    /// <summary>Runs the server others join: leaving ends the game for everyone.</summary>
    Host,

    /// <summary>Joined another player's game.</summary>
    Guest,
}
