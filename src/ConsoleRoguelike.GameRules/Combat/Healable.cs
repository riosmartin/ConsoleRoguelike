using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Combat;

public interface Healable
{
    public HealingResult ReceiveHealing(Healing healing, World world, EventBag eventBag);
}