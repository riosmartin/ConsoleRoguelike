using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Combat;

public interface Healable
{
    public HealingResult ReceiveHealing(Healing healing, World world, EventBag eventBag);
}