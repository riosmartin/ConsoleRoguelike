using ConsoleRoguelike.Demo.Characters.Conversations.Blacksmith;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Characters;

/// <summary>
/// Trades weapons and armor, what is needed to forge and to make fire, and smithing recipes.
/// </summary>
public class Blacksmith : BaseTrader
{
    public Blacksmith(Guid id, string name) : base(id, name, new BlacksmithConversation())
    {

    }

    public override bool Buys(Item item)
    {
        Type type = item.GetType();
        return ItemPool.WeaponsAndArmors.Contains(type) || ItemPool.MetalIngots.Contains(type) || ItemPool.SmithingRecipes.Contains(type)
               || item.Category == ItemCategory.Ammunition || item is WoodLog or Torch or CampfireKit;
    }
}
