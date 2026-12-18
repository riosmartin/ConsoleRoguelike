using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Combat;

public interface Attackable
{
    public int GetResistance(Resistance resistance);
    public AttackResult ReceiveAttack(Attack attack, World world, EventBag eventBag);
    public bool CanBeAttacked();
    public AttackPrediction PredictAttack(Attack attack) => new AttackPrediction(0, 0, 0);
}
