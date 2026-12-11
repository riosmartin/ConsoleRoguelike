namespace ConsoleRoguelike.GameRules.Tests.Items.Mutators;

public class ValueMutatorTests
{
    [Fact]
    public void Constructor_AssignsDelta()
    {
        Assert.Equal(-7, new ValueMutator(-7).ValueDelta);
    }

    [Fact]
    public void Mutate_AddsDeltaToBaseValue()
    {
        BaseItem item = TestItems.Create(baseValue: 50);

        new ValueMutator(25).Mutate(item, new EventBag());

        Assert.Equal(75, item.BaseValue);
    }

    [Fact]
    public void Unmutate_RevertsMutate()
    {
        BaseItem item = TestItems.Create(baseValue: 50);
        ValueMutator mutator = new ValueMutator(25);

        mutator.Mutate(item, new EventBag());
        mutator.Unmutate(item, new EventBag());

        Assert.Equal(50, item.BaseValue);
    }
}
