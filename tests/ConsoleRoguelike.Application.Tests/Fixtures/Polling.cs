namespace ConsoleRoguelike.Application.Tests.Fixtures;

/// <summary>
/// Waits for something that happens on other threads, like a server answering, calling a poll (an update of the screens or the client)
/// between checks, as the game loop would.
/// </summary>
public static class Polling
{
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    public static void Until(Func<bool> condition, Action poll = null, string description = null)
    {
        DateTime limit = DateTime.UtcNow + Timeout;
        while (true)
        {
            poll?.Invoke();
            if (condition())
                return;
            if (DateTime.UtcNow > limit)
                Assert.Fail($"Timed out waiting for {description ?? "the condition"}");
            Thread.Sleep(5);
        }
    }
}
