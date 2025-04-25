using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Application.Screens.Lists.Details;

public class DetailsWriterContext
{
    public PlayerCharacter Hero { get; }
    public World World { get; }

    public DetailsWriterContext(PlayerCharacter hero, World world)
    {
        Hero = hero ?? throw new ArgumentNullException(nameof(hero));
        World = world ?? throw new ArgumentNullException(nameof(world));
    }
}