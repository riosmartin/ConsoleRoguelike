namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

public class TestTradeStand : TradeStand
{
    public TestTradeStand(Trader owner, int hp = 100) : base(Guid.NewGuid(), new ItemContainer(), new ResourceI(hp, 100), owner)
    {

    }
}
