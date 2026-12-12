namespace ConsoleRoguelike.Networking.Tests.Fixtures;

/// <summary>
/// A game message for the tests.
/// </summary>
public record Chat(string Text);

/// <summary>
/// A message type nobody registered.
/// </summary>
public record Unregistered(int Value);
