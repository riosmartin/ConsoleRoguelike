namespace ConsoleRoguelike.Multiplayer.Tests.Fixtures;

/// <summary>
/// A wolf whose AI fails in continuous time, to make a tick fail.
/// </summary>
public class FaultyWolf : Wolf
{
    public FaultyWolf(Guid id) : base(id)
    {

    }

    public override CharacterAction GetAction(World world)
    {
        if (world.TimeMode is TimeMode.Continuous)
            throw new InvalidOperationException("The wolf's AI failed");

        return new PassAction();
    }
}
