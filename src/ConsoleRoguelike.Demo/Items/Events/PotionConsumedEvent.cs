using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Demo.Items.Events;

public record PotionConsumedEvent : Event
{
    public Character Consumer { get; }
    public BaseManaPotion Potion { get; }
    public int ManaRestored { get; }
    public List<CharacterResource> ManaTypes { get; }

    public PotionConsumedEvent(Character consumer, BaseManaPotion potion, int manaRestored, List<CharacterResource> manaTypes)
    {
        Consumer = consumer ?? throw new ArgumentNullException(nameof(consumer));
        Potion = potion ?? throw new ArgumentNullException(nameof(potion));
        ManaRestored = manaRestored;
        ManaTypes = manaTypes ?? throw new ArgumentNullException(nameof(manaTypes));
    }
}