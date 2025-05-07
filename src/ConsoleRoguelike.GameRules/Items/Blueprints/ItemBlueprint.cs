using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Items.Blueprints;

public interface ItemBlueprint
{
    public Item Build(World world);
}

