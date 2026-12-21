using ConsoleRoguelike.Demo.Characters.Conversations.GeneralTrader;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Tools;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Characters;

public class GeneralTrader : BaseTrader
{
    public GeneralTrader(Guid id, string name) : base(id, name, new GeneralTraderConversation())
    {
    }

    public override bool Buys(Item item)
    {
        return item is BaseGatheringTool or BaseAxe or WoodLog or Torch or BaseFabricRoll or Hemp or Rope or Tent or ConsoleRoguelike.Demo.Items.Instances.Recipes.TentRecipeItem ||
               ItemPool.RawMinerals.Contains(item.GetType()) || ItemPool.MetalIngots.Contains(item.GetType());
    }
}
