using ConsoleRoguelike.Shared;
using ConsoleRoguelike.GameRules.Combat;

namespace ConsoleRoguelike.GameRules.Maps;

public interface TileInhabitant : Attackable, Entity
{
    public bool BlocksVision { get; }
    public bool AllowsItemBeneath { get; }
}