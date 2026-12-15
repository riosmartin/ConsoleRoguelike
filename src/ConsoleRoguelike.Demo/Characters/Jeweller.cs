using ConsoleRoguelike.Demo.Characters.Conversations.Jeweller;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Characters;

/// <summary>
/// Trades jewelry.
/// </summary>
public class Jeweller : BaseTrader
{
    public Jeweller(Guid id, string name) : base(id, name, new JewellerConversation())
    {

    }

    public override bool Buys(Item item)
    {
        return ItemPool.Jewelry.Contains(item.GetType());
    }
}
