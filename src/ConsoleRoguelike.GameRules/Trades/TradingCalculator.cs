using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Trades;

public class TradingCalculator
{
    private const float BuyMultiplier = 2;
    private const float SellMultiplier = 0.5f;
    //TODO : Add buyer's reputation with faction
    public int CalculateBuyPrice(Item item, Character buyer, Character seller)
    {
        return (int) (item.Value * (BuyMultiplier - buyer.GetSkill(CharacterSkill.Persuasion) / 200f));
    }

    public int CalculateSellPrice(Item item, Character buyer, Character seller)
    {
        return (int)(item.Value * (SellMultiplier + buyer.GetSkill(CharacterSkill.Persuasion) / 400f));
    }
}