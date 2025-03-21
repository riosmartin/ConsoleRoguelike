using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.GameRules.Maps;

public interface TileInhabitant : Attackable, Entity
{
    public bool BlocksVision { get; }
    public bool AllowsItemBeneath { get; }
}