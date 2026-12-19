using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Inhabitants.Camping;

public class DeployedTent : TileInhabitant, Restorable
{
    public Guid Id { get; }
    public Tent Tent { get; private set; }
    public bool BlocksVision => false;
    public bool AllowsItemBeneath => false;
    public DeployedTent(Guid id, Tent tent)
    {
        Id = id;
        Tent = tent;
    }
    public bool CanBeAttacked() => false;
    public AttackResult ReceiveAttack(Attack attack, World world, EventBag eventBag) => AttackResult.Ignored;
    public int GetResistance(Resistance resistance) => 0;
    public void CaptureState(StateWriter writer) => writer.Write("tent", Tent);
    public void RestoreState(StateReader reader) => Tent = reader.Read<Tent>("tent");
}