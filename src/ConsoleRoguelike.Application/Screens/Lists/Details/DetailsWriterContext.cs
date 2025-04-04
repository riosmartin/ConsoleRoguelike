using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Application.Screens.Lists.Details;

public class DetailsWriterContext
{
    public Character Character { get; }
    public World World { get; }

    public DetailsWriterContext(Character character, World world)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        World = world ?? throw new ArgumentNullException(nameof(world));
    }
}