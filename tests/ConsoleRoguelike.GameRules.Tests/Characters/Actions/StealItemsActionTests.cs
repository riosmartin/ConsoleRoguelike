namespace ConsoleRoguelike.GameRules.Tests.Characters.Actions;

/// <summary>
/// Validation and outcome of <see cref="StealItemsAction"/> (its chance formula is covered in <see cref="StealChanceTests"/>).
/// </summary>
public class StealItemsActionTests
{
    private readonly EventBag _eventBag = new EventBag();
    private readonly TestHumanoid _thief = new TestHumanoid("Thief");
    private readonly TestHumanoid _victim = new TestHumanoid("Victim");
    private readonly Item _item = TestItems.Create(weight: 0.1f);

    public StealItemsActionTests()
    {
        _victim.AddItem(_item);
    }

    private World CreateWorld(Point victimPosition)
    {
        return new TestWorldBuilder().WithInhabitant(_thief, new Point(2, 2)).WithInhabitant(_victim, victimPosition).Build();
    }

    [Fact]
    public void Costs_ConsumesTheTurnWithoutOtherCosts()
    {
        StealItemsAction action = new StealItemsAction(new List<Item> { _item }, _victim);

        Assert.True(action.ConsumesTurn);
        Assert.Empty(action.GetActionCosts(_thief));
    }

    [Fact]
    public void Validate_NonHumanoidPerformer_ReturnsInvalidPerformer()
    {
        TestCreature creature = new TestCreature();
        World world = new TestWorldBuilder().WithInhabitant(creature, new Point(2, 2)).WithInhabitant(_victim, new Point(2, 3)).Build();

        Assert.IsType<InvalidPerformerResult>(new StealItemsAction(new List<Item> { _item }, _victim).Validate(creature, world));
    }

    [Theory]
    [InlineData(2, 3)]
    [InlineData(1, 2)]
    public void Validate_OrthogonallyAdjacentVictimWithTheItems_Succeeds(int x, int y)
    {
        World world = CreateWorld(new Point(x, y));

        Assert.IsType<SuccessfulActionResult>(new StealItemsAction(new List<Item> { _item }, _victim).Validate(_thief, world));
    }

    [Theory]
    [InlineData(3, 3)]
    [InlineData(2, 4)]
    public void Validate_VictimFartherThanOneTile_ReturnsOutOfRange(int x, int y)
    {
        World world = CreateWorld(new Point(x, y));

        Assert.IsType<OutOfRangeResult>(new StealItemsAction(new List<Item> { _item }, _victim).Validate(_thief, world));
    }

    [Fact]
    public void Validate_VictimDoesNotHaveTheItem_ReturnsItemNotFound()
    {
        World world = CreateWorld(new Point(2, 3));

        Assert.IsType<ItemNotFoundResult>(new StealItemsAction(new List<Item> { TestItems.Create() }, _victim).Validate(_thief, world));
    }

    [Fact]
    public void Perform_GuaranteedSteal_MovesTheItemsAndEmitsEvent()
    {
        _thief.AlterStat(CharacterStat.Stealing, 100, _eventBag);
        World world = CreateWorld(new Point(2, 3));
        EventBag eventBag = new EventBag();

        new StealItemsAction(new List<Item> { _item }, _victim).Perform(_thief, world, eventBag);

        Assert.True(_thief.HasItem(_item));
        Assert.False(_victim.HasItem(_item));
        CharacterStoleItemsEvent stole = Assert.IsType<CharacterStoleItemsEvent>(Assert.Single(eventBag.Events));
        Assert.Same(_victim, stole.Target);
    }

    [Fact]
    public void Perform_ImpossibleSteal_KeepsTheItemsAndEmitsFailedEvent()
    {
        _victim.AlterStat(CharacterStat.StealthDetection, 100, _eventBag);
        World world = CreateWorld(new Point(2, 3));
        EventBag eventBag = new EventBag();

        new StealItemsAction(new List<Item> { _item }, _victim).Perform(_thief, world, eventBag);

        Assert.False(_thief.HasItem(_item));
        Assert.True(_victim.HasItem(_item));
        Assert.IsType<CharacterFailedToStealItemsEvent>(Assert.Single(eventBag.Events));
    }

    [Fact]
    public void Perform_GuaranteedSteal_UnequipsTheStolenItemFromTheVictim()
    {
        TestEquipment stolen = new TestEquipment(BodyPart.Head);
        stolen.AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 3));
        _victim.AddItem(stolen);
        _victim.EquipItem(stolen, BodyPart.Head, _eventBag);
        _thief.AlterStat(CharacterStat.Stealing, 1000, _eventBag);
        World world = CreateWorld(new Point(2, 3));

        new StealItemsAction(new List<Item> { stolen }, _victim).Perform(_thief, world, _eventBag);

        Assert.True(_thief.HasItem(stolen));
        Assert.Null(_victim.GetEquipment(BodyPart.Head));
        Assert.Equal(0, _victim.GetStat(CharacterStat.Dodge));
        Assert.Null(_thief.LocateEquipment(stolen));
    }

    [Theory]
    [InlineData(0, 40, 20)]
    [InlineData(1000, 10, 5)]
    public void Perform_PlayerTheft_UsesTotalValueAndOutcome(int detection, int legerdemainXp, int sneakingXp)
    {
        TestPlayer player = new TestPlayer();
        Item second = TestItems.Create(baseValue: 100, condition: 100);
        _victim.AddItem(second);
        _victim.AlterStat(CharacterStat.StealthDetection, detection, _eventBag);
        player.AlterStat(CharacterStat.Stealing, 100, _eventBag);
        World world = new TestWorldBuilder().WithHero(player, new Point(2, 2)).WithInhabitant(_victim, new Point(2, 3)).Build();

        new StealItemsAction(new List<Item> { _item, second }, _victim).Perform(player, world, _eventBag);

        Assert.Equal(legerdemainXp, SkillExperience.CurrentXp(player.GetBaseSkill(CharacterSkill.Legerdemain)));
        Assert.Equal(sneakingXp, SkillExperience.CurrentXp(player.GetBaseSkill(CharacterSkill.Sneaking)));
    }
}
