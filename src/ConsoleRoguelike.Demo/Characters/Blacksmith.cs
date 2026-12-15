using ConsoleRoguelike.Demo.Characters.Conversations.Blacksmith;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Characters;

/// <summary>
/// Trades weapons and armor.
/// </summary>
public class Blacksmith : BaseTrader
{
    public Blacksmith(Guid id, string name) : base(id, name, new BlacksmithConversation())
    {

    }

    public override bool Buys(Item item)
    {
        return ItemPool.WeaponsAndArmors.Contains(item.GetType());
    }
}
