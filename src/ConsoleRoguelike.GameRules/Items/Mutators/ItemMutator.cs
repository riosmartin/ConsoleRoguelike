using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Items.Mutators;

public interface ItemMutator
{
    public void Mutate(Item item, EventBag eventBag);
    public void Unmutate(Item item, EventBag eventBag);
}