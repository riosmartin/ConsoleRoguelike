using ConsoleRoguelike.Demo.Characters.Conversations.Alchemist;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Characters;

/// <summary>
/// Trades potions and berries, and buys the empty flasks back.
/// </summary>
public class Alchemist : BaseTrader
{
    public Alchemist(Guid id, string name) : base(id, name, new AlchemistConversation())
    {

    }

    public override bool Buys(Item item)
    {
        return ItemPool.Potions.Contains(item.GetType()) || ItemPool.Berries.Contains(item.GetType()) || item is EmptyFlask;
    }
}
