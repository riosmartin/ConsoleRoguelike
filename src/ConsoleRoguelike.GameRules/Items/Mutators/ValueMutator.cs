using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Items.Mutators;

public class ValueMutator : ItemMutator
{
    public int ValueDelta { get; }

    public ValueMutator(int valueDelta)
    {
        ValueDelta = valueDelta;
    }

    public void Mutate(Item item, EventBag eventBag)
    {
        item.AlterBaseValue(ValueDelta);
    }
    public void Unmutate(Item item, EventBag eventBag)
    {
        item.AlterBaseValue(-ValueDelta);
    }
}