using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters;

/// <summary>
/// Placed where a player died, until another player resurrects them next to it (<see cref="Actions.ResurrectAction"/>).
/// It blocks the way but not the vision, and it can't be attacked or destroyed.
/// </summary>
public class Headstone : TileInhabitant, Restorable
{
    public Guid Id { get; }

    /// <summary>
    /// The dead player.
    /// </summary>
    public PlayerCharacter Player { get; }

    public bool BlocksVision => false;

    public bool AllowsItemBeneath => true;

    public Headstone(Guid id, PlayerCharacter player)
    {
        Id = id;
        Player = player ?? throw new ArgumentNullException(nameof(player));
    }

    public void CaptureState(StateWriter writer)
    {
        writer.Write("player", Player);
    }

    public void RestoreState(StateReader reader)
    {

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
}
