using ConsoleRoguelike.Demo.Characters.Conversations.Innkeeper;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Characters;

/// <summary>
/// Trades drinks, dishes, basic food and cooking recipes, and rents beds.
/// </summary>
public class Innkeeper : BaseTrader
{
    public Innkeeper(Guid id, string name) : base(id, name, new InnkeeperConversation())
    {

    }

    public override bool Buys(Item item)
    {
        Type type = item.GetType();
        return ItemPool.Drinks.Contains(type) || ItemPool.Dishes.Contains(type) || ItemPool.BasicFood.Contains(type) || ItemPool.CookingRecipes.Contains(type);
    }
}
