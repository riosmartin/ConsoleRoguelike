namespace ConsoleRoguelike.Multiplayer.Messages;

public enum ActionRejectionReason
{
    NotPlaying,
    NotYourTurn,
    Unreadable,
    Invalid,

    /// <summary>
    /// It was chosen before the party travelled or before switching to turn-based time, or by a player who died meanwhile.
    /// It isn't an error of the player.
    /// </summary>
    OutOfDate,
}
