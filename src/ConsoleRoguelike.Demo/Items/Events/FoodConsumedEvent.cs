using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Events;

public record FoodConsumedEvent : Event
{
    public Character Consumer { get; }
    public Item Food { get; }
    public int FoodRestored { get; }

    public FoodConsumedEvent(Character consumer, Item food, int foodRestored)
    {
        Consumer = consumer ?? throw new ArgumentNullException(nameof(consumer));
        Food = food ?? throw new ArgumentNullException(nameof(food));
        FoodRestored = foodRestored;
    }
}
