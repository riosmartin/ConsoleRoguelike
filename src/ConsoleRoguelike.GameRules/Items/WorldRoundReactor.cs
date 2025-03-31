using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Items;

public interface WorldRoundItemReactor
{
    public void OnRoundStarted(World world, int currentRound, Item item, Character character, EventBag eventBag);
    public void OnRoundStarted(World world, int currentRound, Item item, Point tile, EventBag eventBag);
}