namespace ConsoleRoguelike.GameRules.Tests.Characters.Actions;

public class TradePriceTests
{
    private readonly EventBag _eventBag = new EventBag();

    private TestHumanoid CreateTrader(int persuasion)
    {
        TestHumanoid trader = new TestHumanoid();
        if (persuasion != 0)
            trader.AlterBonusSkill(CharacterSkill.Persuasion, persuasion, _eventBag);
        return trader;
    }

    [Theory]
    [InlineData(0, 200)]
    [InlineData(50, 175)]
    [InlineData(100, 150)]
    public void CalculateBuyPrice_DoublesValueReducedByBuyerBartering(int buyerPersuasion, int expected)
    {
        Item item = TestItems.Create(baseValue: 100);

        int price = BuyItemsAction.CalculateBuyPrice(item, CreateTrader(buyerPersuasion), CreateTrader(0));

        Assert.Equal(expected, price);
    }

    [Fact]
    public void CalculateBuyPrice_IgnoresSellerBartering()
    {
        Item item = TestItems.Create(baseValue: 100);

        Assert.Equal(200, BuyItemsAction.CalculateBuyPrice(item, CreateTrader(0), CreateTrader(100)));
    }

    [Fact]
    public void CalculateBuyPrice_UsesTheAdjustedItemValue()
    {
        Item item = TestItems.Create(baseValue: 100, condition: 100, quality: 100);

        Assert.Equal(400, BuyItemsAction.CalculateBuyPrice(item, CreateTrader(0), CreateTrader(0)));
    }

    [Theory]
    [InlineData(-50, 200)]
    [InlineData(40, 180)]
    [InlineData(400, 150)]
    public void CalculateBuyPrice_FollowsTheBarteringStatFrom0To100(int bartering, int expected)
    {
        TestHumanoid buyer = CreateTrader(0);
        buyer.AlterStat(CharacterStat.Bartering, bartering, _eventBag);

        Assert.Equal(expected, BuyItemsAction.CalculateBuyPrice(TestItems.Create(baseValue: 100), buyer, CreateTrader(0)));
    }

    [Theory]
    [InlineData(-50, 50)]
    [InlineData(40, 60)]
    [InlineData(400, 75)]
    public void CalculateSellPrice_FollowsTheBarteringStatFrom0To100(int bartering, int expected)
    {
        TestHumanoid seller = CreateTrader(0);
        seller.AlterStat(CharacterStat.Bartering, bartering, _eventBag);

        Assert.Equal(expected, SellItemsAction.CalculateSellPrice(TestItems.Create(baseValue: 100), CreateTrader(0), seller));
    }

    [Theory]
    [InlineData(0, 50)]
    [InlineData(40, 60)]
    [InlineData(100, 75)]
    public void CalculateSellPrice_HalvesValueIncreasedBySellerBartering(int sellerPersuasion, int expected)
    {
        Item item = TestItems.Create(baseValue: 100);

        int price = SellItemsAction.CalculateSellPrice(item, CreateTrader(0), CreateTrader(sellerPersuasion));

        Assert.Equal(expected, price);
    }

    [Fact]
    public void CalculateSellPrice_IgnoresBuyerBartering()
    {
        Item item = TestItems.Create(baseValue: 100);

        Assert.Equal(50, SellItemsAction.CalculateSellPrice(item, CreateTrader(100), CreateTrader(0)));
    }
}
