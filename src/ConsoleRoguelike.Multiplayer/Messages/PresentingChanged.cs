namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// A player started presenting something that takes time, like an animation, or finished presenting it. In continuous time the clock
/// doesn't tick while any player is presenting, so everyone sees it whole.
/// </summary>
public record PresentingChanged(bool Presenting);
