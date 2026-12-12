using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Inhabitants.Signposts;

public class Signpost : TileInhabitant, Restorable
{
    public bool BlocksVision => false;

    public bool AllowsItemBeneath => false;


    public Guid Id { get; }

    public SignpostMessage Message { get; }

    public Signpost(Guid id, SignpostMessage message)
    {
        Id = id;
        Message = message;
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
        writer.Write("message", Message);
    }

    public void RestoreState(StateReader reader)
    {

    }
}
