using ConsoleRoguelike.GameRules;
using ConsoleRoguelike.GameRules.Events;

namespace GameRules.Combat;

public interface Attackable
{
    //Add Resistances
    public AttackResult ReceiveAttack(Attack attack, GameState gameState, EventBag eventBag);
}