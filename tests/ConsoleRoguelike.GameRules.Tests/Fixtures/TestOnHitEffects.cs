namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

/// <summary>
/// On-hit effect that records every application.
/// </summary>
public class TestOnHitEffect : OnHitEffect
{
    public List<(Character Owner, TileInhabitant Target)> Applications { get; } = new List<(Character, TileInhabitant)>();

    public void Apply(Character owner, TileInhabitant target, World world, EventBag eventBag)
    {
        Applications.Add((owner, target));
    }
}
