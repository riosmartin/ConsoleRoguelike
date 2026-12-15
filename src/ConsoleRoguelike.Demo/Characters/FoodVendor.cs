using ConsoleRoguelike.Demo.Characters.Conversations.FoodVendor;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Characters;

/// <summary>
/// Trades food ingredients, berries among them.
/// </summary>
public class FoodVendor : BaseTrader
{
    public FoodVendor(Guid id, string name) : base(id, name, new FoodVendorConversation())
    {

    }

    public override bool Buys(Item item)
    {
        return ItemPool.FoodIngredients.Contains(item.GetType());
    }
}
