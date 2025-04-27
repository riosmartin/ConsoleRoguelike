using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Shared;
using ConsoleRoguelike.GameRules.Trades;

namespace ConsoleRoguelike.Demo.Trading;

public class WeaponRack : TradeStand
{
    public WeaponRack(ItemContainer wares, 
                      ResourceI hp, 
                      Trader owner) : base(wares, hp, owner)
    {

    }
}