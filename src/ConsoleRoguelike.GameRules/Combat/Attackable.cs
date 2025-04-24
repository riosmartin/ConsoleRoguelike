using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Combat;

public interface Attackable
{
    public int PhysicalResistance { get; }
    public int MagicalResistance { get; }
    public int PhantasmalResistance { get; }
    public AttackResult ReceiveAttack(Attack attack, World world, EventBag eventBag);
    public bool CanBeAttacked();
}