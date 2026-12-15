using ConsoleRoguelike.Demo.Characters.AI;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Characters.Factions;
using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.Demo.Characters;

/// <summary>
/// Strolls between its home and the places of Lindernix, or stays where it is without a home, and runs away from whoever attacks it.
/// </summary>
public class Citizen : BaseNpc
{
    private const int MinPause = 10;
    private const int MaxPause = 30;

    /// <summary>
    /// A tile inside its house.
    /// </summary>
    public Point Home { get; private set; } = Point.None;

    public Citizen(Guid id, string name) : base(id, name, 100, 50, null, CreateAI())
    {
        AddFaction(CharacterFaction.Citizen);
    }

    public void AssignHome(Point home)
    {
        Home = home;
    }

    //Its route isn't saved, as the rest of the AI's state.
    public override void CaptureState(StateWriter writer)
    {
        base.CaptureState(writer);
        writer.Write("home", Home);
    }

    public override void RestoreState(StateReader reader)
    {
        base.RestoreState(reader);
        Home = reader.Read<Point>("home");
    }

    private static CharacterAI CreateAI()
    {
        StrollBehavior stroll = new StrollBehavior(new Random(), x => Lindernix.GetStrollPlaces(((Citizen)x).Home), Lindernix.Passages, MinPause, MaxPause);
        return new CharacterAI(new FleeBehavior(new CharacterDetector()), stroll);
    }
}
