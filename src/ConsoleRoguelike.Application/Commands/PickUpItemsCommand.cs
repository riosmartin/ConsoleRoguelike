using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Application.Commands;

public class PickUpItemsCommand : Command
{
    public PickUpItemsCommand()
    {
        
    }

    public void Execute(World world, RootScreen rootScreen)
    {
        Point performerPosition = world.CurrentMap.GetInhabitantPosition(rootScreen.Session.Hero);
        ItemContainer itemContainer = world.CurrentMap.GetItemContainerAt(performerPosition);
        
        if (itemContainer is null)
            return;

        if (itemContainer.Items.Count == 1)
        {
            rootScreen.Session.SubmitAction(new LootItemsFromTileAction(new List<Item>(itemContainer.Items), performerPosition));
            return;
        } else if (itemContainer.Items.Count > 1)
        {
            rootScreen.OpenLootScreen(performerPosition);
        }
    }

}