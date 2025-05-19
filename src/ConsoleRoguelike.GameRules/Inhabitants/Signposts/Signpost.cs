using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Inhabitants.Signposts;

public class Signpost : TileInhabitant
{
    public bool BlocksVision => false;

    public bool AllowsItemBeneath => false;

    public int PhysicalResistance => 0;

    public int MagicalResistance => 0;

    public int PhantasmalResistance => 0;

    public Guid Id { get; }

    public bool CanBeAttacked()
    {
        return false;
    }

    public AttackResult ReceiveAttack(Attack attack, World world, EventBag eventBag)
    {
        return AttackResult.Ignored;
    }
}

