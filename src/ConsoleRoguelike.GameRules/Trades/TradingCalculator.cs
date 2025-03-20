using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Trades;

public class TradingCalculator
{
    private const float BuyMultiplier = 2;
    private const float SellMultiplier = 0.5f;
    //TODO : Add buyer's reputation with faction
    public int CalculateBuyPrice(Item item, Trader buyer, Trader seller)
    {
        return (int) (item.Value * (BuyMultiplier - buyer.Bartering / 200f));
    }

    public int CalculateSellPrice(Item item, Trader buyer, Trader seller)
    {
        return (int)(item.Value * (SellMultiplier + buyer.Bartering / 400f));
    }
}