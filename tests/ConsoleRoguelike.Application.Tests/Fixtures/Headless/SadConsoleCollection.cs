namespace ConsoleRoguelike.Application.Tests.Fixtures.Headless;

/// <summary>
/// Every test that creates SadConsole screens belongs to this collection: they share the global headless host
/// and its keyboard, so they run one at a time.
/// </summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public class SadConsoleCollection : ICollectionFixture<SadConsoleFixture>
{
    public const string Name = "SadConsole";
}
