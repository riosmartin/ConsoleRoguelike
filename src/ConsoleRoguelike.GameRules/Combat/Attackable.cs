using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Combat;

public interface Attackable
{
    //TODO : Add Resistances
    public AttackResult ReceiveAttack(Attack attack, World world, EventBag eventBag);
}