using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Demo.Items.Events;

public record PotionConsumedEvent : Event
{
    public Character Consumer { get; }
    public BaseManaPotion Potion { get; }
    public Dictionary<CharacterResource, int> ManaRestored { get; }

    public PotionConsumedEvent(Character consumer, BaseManaPotion potion, Dictionary<CharacterResource, int> manaRestored)
    {
        Consumer = consumer ?? throw new ArgumentNullException(nameof(consumer));
        Potion = potion ?? throw new ArgumentNullException(nameof(potion));
        ManaRestored = manaRestored ?? throw new ArgumentNullException(nameof(manaRestored));
    }
}