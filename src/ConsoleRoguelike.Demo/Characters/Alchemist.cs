using ConsoleRoguelike.Demo.Characters.Conversations.Alchemist;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Characters;

/// <summary>
/// Trades potions, berries, flasks and alchemy recipes.
/// </summary>
public class Alchemist : BaseTrader
{
    public Alchemist(Guid id, string name) : base(id, name, new AlchemistConversation())
    {

    }

    public override bool Buys(Item item)
    {
        Type type = item.GetType();
        return ItemPool.Potions.Contains(type) || ItemPool.Berries.Contains(type) || ItemPool.AlchemyRecipes.Contains(type)
               || item is EmptyFlask or WaterFlask or AloeVera;
    }
}
