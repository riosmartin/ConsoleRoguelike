using ConsoleRoguelike.Demo.Characters.Conversations.Banker;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Characters;

/// <summary>
/// Opens the party's stash, which isn't in its inventory. It trades nothing.
/// </summary>
public class Banker : BaseTrader
{
    public Banker(Guid id, string name) : base(id, name, new BankerConversation())
    {

    }

    public override bool Buys(Item item)
    {
        return false;
    }
}
