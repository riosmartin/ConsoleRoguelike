using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.GameRules.States;

/// <summary>
/// Finds the entities and maps that captured references point to.
/// </summary>
public interface StateResolver
{
    Entity ResolveEntity(Guid id);
    TileMap ResolveMap(Guid id);
}
