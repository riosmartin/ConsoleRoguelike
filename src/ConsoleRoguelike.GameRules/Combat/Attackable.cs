using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Combat;

public interface Attackable
{
    //TODO : Add Resistances
    public AttackResult ReceiveAttack(Attack attack, World world, EventBag eventBag);
}