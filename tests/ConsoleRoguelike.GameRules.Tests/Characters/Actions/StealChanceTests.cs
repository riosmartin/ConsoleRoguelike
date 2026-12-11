namespace ConsoleRoguelike.GameRules.Tests.Characters.Actions;

public class StealChanceTests
{
    private readonly EventBag _eventBag = new EventBag();

    private TestHumanoid CreateThief(int stealing)
    {
        TestHumanoid thief = new TestHumanoid("Thief");
        if (stealing != 0)
            thief.AlterStat(CharacterStat.Stealing, stealing, _eventBag);
        return thief;
    }

    private TestHumanoid CreateVictim(int stealthDetection)
    {
        TestHumanoid victim = new TestHumanoid("Victim");
        if (stealthDetection != 0)
            victim.AlterStat(CharacterStat.StealthDetection, stealthDetection, _eventBag);
        return victim;
    }

    [Theory]
    [InlineData(0, 0, 0.1f, 0.5f)]
    [InlineData(10, 0, 0.1f, 0.75f)]
    [InlineData(0, 10, 0.1f, 0.25f)]
    [InlineData(0, 0, 1.1f, 0.25f)]
    [InlineData(20, 0, 0.1f, 1f)]
    [InlineData(0, 20, 0.1f, 0f)]
    [InlineData(100, 0, 0.1f, 1f)]
    [InlineData(0, 100, 0.1f, 0f)]
    public void GetItemStealChance_DependsOnStealingDetectionAndWeight(int stealing, int detection, float weight, float expected)
    {
        Item item = TestItems.Create(weight: weight);

        float chance = StealItemsAction.GetItemStealChance(CreateThief(stealing), CreateVictim(detection), item);

        Assert.Equal(expected, chance, 4);
    }

    [Fact]
    public void GetStealChance_SingleItem_ReturnsItsChance()
    {
        Item item = TestItems.Create(weight: 0.1f);

        Assert.Equal(0.5f, StealItemsAction.GetStealChance(CreateThief(0), CreateVictim(0), new List<Item> { item }), 4);
    }

    [Fact]
    public void GetStealChance_SeveralItems_MultipliesTheirChances()
    {
        List<Item> items = new List<Item> { TestItems.Create(weight: 0.1f), TestItems.Create(weight: 1.1f) };

        float chance = StealItemsAction.GetStealChance(CreateThief(0), CreateVictim(0), items);

        Assert.Equal(0.5f * 0.25f, chance, 4);
    }

    [Fact]
    public void GetStealChance_NoItems_ReturnsZero()
    {
        Assert.Equal(0f, StealItemsAction.GetStealChance(CreateThief(0), CreateVictim(0), new List<Item>()));
    }

    [Fact]
    public void GetStealChance_ImpossibleFirstItem_ReturnsZero()
    {
        List<Item> items = new List<Item> { TestItems.Create(weight: 10f), TestItems.Create(weight: 0.1f) };

        float chance = StealItemsAction.GetStealChance(CreateThief(0), CreateVictim(0), items);

        Assert.Equal(0f, chance);
    }

    [Fact]
    public void GetStealChance_ImpossibleLastItem_ReturnsZero()
    {
        List<Item> items = new List<Item> { TestItems.Create(weight: 0.1f), TestItems.Create(weight: 10f) };

        float chance = StealItemsAction.GetStealChance(CreateThief(0), CreateVictim(0), items);

        Assert.Equal(0f, chance);
    }

    [Fact]
    public void GetStealChance_GuaranteedItems_ReturnsOne()
    {
        List<Item> items = new List<Item> { TestItems.Create(weight: 0.1f), TestItems.Create(weight: 0.1f) };

        float chance = StealItemsAction.GetStealChance(CreateThief(100), CreateVictim(0), items);

        Assert.Equal(1f, chance);
    }
}
