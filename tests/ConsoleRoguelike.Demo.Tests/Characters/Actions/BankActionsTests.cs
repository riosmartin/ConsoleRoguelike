namespace ConsoleRoguelike.Demo.Tests.Characters.Actions;

/// <summary>
/// The four actions of the stash.
/// </summary>
public class BankActionsTests
{
    private readonly BankVault _vault = new BankVault(Guid.NewGuid());
    private readonly Hero _hero = TestCharacters.CreateHero();
    private readonly Hero _friend = TestCharacters.CreateHero();
    private readonly World _world;
    private readonly EventBag _eventBag = new EventBag();

    public BankActionsTests()
    {
        _world = new TestWorldBuilder().WithInhabitant(_hero, new Point(1, 1)).WithInhabitant(_vault, new Point(9, 9)).Build();
        _hero.AlterGold(300 - _hero.Gold, _eventBag);
    }

    private void Perform(CharacterAction action, Character performer)
    {
        Assert.IsType<SuccessfulActionResult>(action.Validate(performer, _world));
        action.Perform(performer, _world, _eventBag);
    }

    [Fact]
    public void DepositItems_UnequipsThemAndMovesThem()
    {
        Item ring = DemoItems.Create(typeof(Ring));
        _hero.AddItem(ring);
        _hero.EquipItem(ring, BodyPart.LeftFinger, _eventBag);

        Perform(new DepositItemsAction(new List<Item> { ring }, _vault), _hero);

        Assert.Null(_hero.GetEquipment(BodyPart.LeftFinger));
        Assert.False(_hero.HasItem(ring));
        Assert.True(_vault.HasItem(ring));
        Assert.Equal(new[] { ring }, Assert.Single(_eventBag.Events.OfType<CharacterDepositedItemsEvent>()).Items);
    }

    [Fact]
    public void WithdrawItems_GivesThemToWhoeverOfThePartyWithdrawsThem()
    {
        Item ring = DemoItems.Create(typeof(Ring));
        _hero.AddItem(ring);
        Perform(new DepositItemsAction(new List<Item> { ring }, _vault), _hero);

        Perform(new WithdrawItemsAction(new List<Item> { ring }, _vault), _friend);

        Assert.True(_friend.HasItem(ring));
        Assert.Empty(_vault.GetItems());
        Assert.Same(_friend, Assert.Single(_eventBag.Events.OfType<CharacterWithdrewItemsEvent>()).Character);
    }

    [Fact]
    public void Gold_IsMovedBothWaysWithoutFees()
    {
        Perform(new DepositGoldAction(300, _vault), _hero);
        Assert.Equal((0, 300), (_hero.Gold, _vault.Gold));

        int friendGold = _friend.Gold;
        Perform(new WithdrawGoldAction(120, _vault), _friend);

        Assert.Equal((friendGold + 120, 180), (_friend.Gold, _vault.Gold));
        Assert.Equal(300, Assert.Single(_eventBag.Events.OfType<CharacterDepositedGoldEvent>()).Amount);
        Assert.Equal(120, Assert.Single(_eventBag.Events.OfType<CharacterWithdrewGoldEvent>()).Amount);
    }

    //Someone else of the party can have moved it in between.
    [Fact]
    public void Validate_WhatIsNotThereAnymore_IsRefused()
    {
        List<Item> gone = new List<Item> { DemoItems.Create(typeof(Apple)) };

        Assert.IsType<ItemNotFoundResult>(new DepositItemsAction(gone, _vault).Validate(_hero, _world));
        Assert.IsType<ItemNotFoundResult>(new WithdrawItemsAction(gone, _vault).Validate(_hero, _world));
        Assert.IsType<InsufficientGoldResult>(new DepositGoldAction(301, _vault).Validate(_hero, _world));
        Assert.IsType<InsufficientGoldResult>(new WithdrawGoldAction(1, _vault).Validate(_hero, _world));
    }

    [Fact]
    public void Validate_AnAnimal_IsAnInvalidPerformer()
    {
        Wolf wolf = new Wolf(Guid.NewGuid());
        CharacterAction[] actions =
        {
            new DepositItemsAction(new List<Item>(), _vault), new WithdrawItemsAction(new List<Item>(), _vault),
            new DepositGoldAction(1, _vault), new WithdrawGoldAction(1, _vault),
        };

        Assert.All(actions, x => Assert.IsType<InvalidPerformerResult>(x.Validate(wolf, _world)));
        Assert.All(actions, x => Assert.Empty(x.GetActionCosts(_hero)));
    }
}
