using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Inhabitants.Signposts;

public class Signpost : TileInhabitant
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
}

