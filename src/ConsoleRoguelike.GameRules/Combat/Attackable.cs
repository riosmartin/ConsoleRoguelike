using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Combat;

public interface Attackable
{
    //Add Resistances
    public AttackResult ReceiveAttack(Attack attack, World world, EventBag eventBag);
}