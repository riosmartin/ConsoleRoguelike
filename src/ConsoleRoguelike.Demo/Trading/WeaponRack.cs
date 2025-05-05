using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Shared;
using ConsoleRoguelike.GameRules.Trades;

namespace ConsoleRoguelike.Demo.Trading;

public class WeaponRack : TradeStand
{
    public WeaponRack(Guid id,
                      ItemContainer wares, 
                      int currentHp, 
                      Trader owner) : base(id, wares, new ResourceI(currentHp, 100), owner)
    {

    }
}