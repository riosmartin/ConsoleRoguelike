using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.GameRules.Tests.Crafting;

/// <summary>
/// Where the sources are found and which one is used.
/// </summary>
public class CraftingSourcesTests
{
    private static readonly Point Position = new Point(5, 5);

    private readonly TestPlayer _player = new TestPlayer();
    private readonly EventBag _eventBag = new EventBag();
    private readonly TestWorldBuilder _builder = new TestWorldBuilder();

    private SourcePlan Find(CraftingSource source = CraftingSource.Fire, bool allowsCarried = true, Dictionary<CharacterResource, int> unpaidCosts = null)
    {
        World world = _builder.WithHero(_player, Position).Build();
        TestRecipe recipe = new TestRecipe { Requirements = new CraftingRequirement[] { new SourceRequirement(source, allowsCarried) } };

        return CraftingSources.FindAll(_player, recipe, world, new List<Item>(), unpaidCosts ?? new Dictionary<CharacterResource, int>()).Single();
    }

    private void GiveRedMagic(int mana)
    {
        _player.AlterBonusSkill(CharacterSkill.RedMagic, 10, _eventBag);
        _player.AlterResourceCurrentValue(CharacterResource.RedMana, mana, _eventBag);
    }

    public static TheoryData<int, int> Around => new TheoryData<int, int>
    {
        { 0, -1 }, { 1, -1 }, { 1, 0 }, { 1, 1 }, { 0, 1 }, { -1, 1 }, { -1, 0 }, { -1, -1 },
    };

    [Theory]
    [MemberData(nameof(Around))]
    public void FindAll_ATileOfThe8Around_GivesItsSource(int x, int y)
    {
        _builder.WithTile(Position + new Point(x, y), Tile.Hearth);

        Assert.Equal(Tile.Hearth, Find().Match.Tile);
    }

    [Theory]
    [InlineData(2, 0)]
    [InlineData(2, 2)]
    [InlineData(1, -2)]
    public void FindAll_ATileFurtherAway_DoesntCount(int x, int y)
    {
        _builder.WithTile(Position + new Point(x, y), Tile.Hearth);

        Assert.False(Find().IsMet);
    }

    [Fact]
    public void FindAll_AtTheEdgeOfTheMap_DoesntLookOutside()
    {
        World world = _builder.WithHero(_player, new Point(0, 0)).Build();
        TestRecipe recipe = new TestRecipe { Requirements = new CraftingRequirement[] { new SourceRequirement(CraftingSource.Fire) } };

        Assert.False(CraftingSources.FindAll(_player, recipe, world, new List<Item>(), new Dictionary<CharacterResource, int>()).Single().IsMet);
    }

    [Theory]
    [InlineData(Tile.Hearth, CraftingSource.Fire)]
    [InlineData(Tile.Water, CraftingSource.Water)]
    [InlineData(Tile.Anvil, CraftingSource.Anvil)]
    public void Tiles_GiveTheirSourceOnly(Tile tile, CraftingSource source)
    {
        Assert.Equal(new[] { source }, Enum.GetValues<CraftingSource>().Where(x => tile.Provides(x)));
        Assert.False(Tile.StoneFloor.Provides(source));
    }

    [Fact]
    public void FindAll_ATile_IsUsedBeforeWhatIsOnTheMap()
    {
        _builder.WithTile(Position + new Point(1, 1), Tile.Hearth).WithInhabitant(new TestExpiringInhabitant(), Position + new Point(0, -1));

        Assert.Equal(Tile.Hearth, Find().Match.Tile);
    }

    [Fact]
    public void FindAll_WhatIsOnTheMap_IsUsedBeforeWhatIsCarried()
    {
        TestExpiringInhabitant fire = new TestExpiringInhabitant();
        _builder.WithInhabitant(fire, Position + new Point(-1, 1));
        _player.AddItem(new TestProviderItem(CraftingSource.Fire));

        Assert.Same(fire, Find().Match.Provider);
    }

    [Fact]
    public void FindAll_WhatIsntSpent_IsUsedBeforeWhatIs()
    {
        TestProviderItem lasting = new TestProviderItem(CraftingSource.Fire, isSpentByUse: false, value: 99);
        _player.AddItem(new TestProviderItem(CraftingSource.Fire, isSpentByUse: true, value: 1));
        _player.AddItem(lasting);

        Assert.Same(lasting, Find().Match.Provider);
    }

    [Fact]
    public void FindAll_AmongTheSpent_TheCheapestIsUsed()
    {
        TestProviderItem cheapest = new TestProviderItem(CraftingSource.Fire, isSpentByUse: true, value: 1);
        _player.AddItem(new TestProviderItem(CraftingSource.Fire, isSpentByUse: true, value: 9));
        _player.AddItem(cheapest);

        Assert.Same(cheapest, Find().Match.Provider);
    }

    [Fact]
    public void FindAll_AnItem_IsUsedBeforeAnAbility()
    {
        GiveRedMagic(10);
        TestProviderItem item = new TestProviderItem(CraftingSource.Fire, isSpentByUse: true);
        _player.AddItem(item);
        _builder.WithAbilities(new TestProviderAbility());

        Assert.Same(item, Find().Match.Provider);
    }

    [Fact]
    public void FindAll_AnAbilityWithTheSkillAndTheMana_IsTheLastResort()
    {
        GiveRedMagic(2);
        TestProviderAbility ability = new TestProviderAbility();
        _builder.WithAbilities(ability);

        Assert.Same(ability, Find().Match.Provider);
    }

    [Fact]
    public void FindAll_AnAbilityWithoutTheSkill_DoesntCount()
    {
        _player.AlterResourceMaxValue(CharacterResource.RedMana, 10, _eventBag);
        _player.AlterResourceCurrentValue(CharacterResource.RedMana, 10, _eventBag);
        _builder.WithAbilities(new TestProviderAbility());

        Assert.False(Find().IsMet);
    }

    [Theory]
    [InlineData(2, 0, true)]
    [InlineData(1, 0, false)]
    [InlineData(2, 1, false)]
    [InlineData(3, 1, true)]
    public void FindAll_AnAbility_NeedsItsManaBesidesWhatIsUnpaid(int mana, int unpaid, bool expected)
    {
        GiveRedMagic(mana);
        _builder.WithAbilities(new TestProviderAbility());

        Assert.Equal(expected, Find(unpaidCosts: new Dictionary<CharacterResource, int> { { CharacterResource.RedMana, unpaid } }).IsMet);
    }

    [Fact]
    public void FindAll_WhenWhatIsCarriedDoesntCount_OnlyWhatIsAroundDoes()
    {
        GiveRedMagic(10);
        _player.AddItem(new TestProviderItem(CraftingSource.Fire));
        _builder.WithAbilities(new TestProviderAbility());

        Assert.False(Find(allowsCarried: false).IsMet);
    }

    [Fact]
    public void FindAll_AnEquippedItemOrNot_OnlyGivesItsOwnSource()
    {
        _player.AddItem(new TestProviderItem(CraftingSource.Fire));

        Assert.False(Find(CraftingSource.Water).IsMet);
    }
}
