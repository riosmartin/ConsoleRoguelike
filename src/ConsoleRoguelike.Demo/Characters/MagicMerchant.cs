using ConsoleRoguelike.Demo.Characters.Conversations.MagicMerchant;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Items.Instances.Wands;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Characters;

/// <summary>
/// Trades wands, also inert ones, scrolls and magic recipes.
/// </summary>
public class MagicMerchant : BaseTrader
{
    public MagicMerchant(Guid id, string name) : base(id, name, new MagicMerchantConversation())
    {

    }

    public override bool Buys(Item item)
    {
        Type type = item.GetType();
        return ItemPool.Wands.Contains(type) || ItemPool.Scrolls.Contains(type) || ItemPool.MagicRecipes.Contains(type) || item is InertWand;
    }
}
