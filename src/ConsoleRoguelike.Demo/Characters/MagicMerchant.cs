using ConsoleRoguelike.Demo.Characters.Conversations.MagicMerchant;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Items.Instances.Wands;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Characters;

/// <summary>
/// Trades wands, also inert ones, and scrolls.
/// </summary>
public class MagicMerchant : BaseTrader
{
    public MagicMerchant(Guid id, string name) : base(id, name, new MagicMerchantConversation())
    {

    }

    public override bool Buys(Item item)
    {
        return ItemPool.Wands.Contains(item.GetType()) || ItemPool.Scrolls.Contains(item.GetType()) || item is InertWand;
    }
}
