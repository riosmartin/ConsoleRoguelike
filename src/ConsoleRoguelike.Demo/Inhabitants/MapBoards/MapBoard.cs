using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Inhabitants.MapBoards;

/// <summary>
/// Shows the map of the city to whoever bumps into it.
/// </summary>
public class MapBoard : TileInhabitant, Restorable
{
    public bool BlocksVision => false;

    public bool AllowsItemBeneath => false;

    public Guid Id { get; }

    public MapBoard(Guid id)
    {
        Id = id;
    }

    public bool CanBeAttacked()
    {
        return false;
    }

    public AttackResult ReceiveAttack(Attack attack, World world, EventBag eventBag)
    {
        return AttackResult.Ignored;
    }

    public int GetResistance(Resistance resistance)
    {
        return 0;
    }

    public void CaptureState(StateWriter writer)
    {

    }

    public void RestoreState(StateReader reader)
    {

    }
}
