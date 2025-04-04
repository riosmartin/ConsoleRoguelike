using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Demo.Items.Events;

public record BerryConsumedEvent : Event
{
    public Character Consumer { get; }
    public BaseBerry Berry { get; }
    public int ManaRestored { get; }
    public int FoodRestored { get; }
    public CharacterResource ManaType { get; }

    public BerryConsumedEvent(Character consumer, BaseBerry berry, int manaRestored, int foodRestored, CharacterResource manaType)
    {
        Consumer = consumer ?? throw new ArgumentNullException(nameof(consumer));
        Berry = berry ?? throw new ArgumentNullException(nameof(berry));
        ManaRestored = manaRestored;
        FoodRestored = foodRestored;
        ManaType = manaType;
    }
}