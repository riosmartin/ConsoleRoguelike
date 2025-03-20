using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Main;
using ConsoleRoguelike.GameRules;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Commands;

public class PickUpItemsCommand : Command
{
    public PickUpItemsCommand()
    {
        
    }

    public void Execute(World world, RootScreen rootScreen)
    {
        Point performerPosition = world.CurrentMap.GetInhabitantPosition(world.Hero);
        ItemContainer itemContainer = world.CurrentMap.GetItemContainerAt(performerPosition);
        
        if (itemContainer is null)
            return;

        if (itemContainer.Items.Count == 1)
        {
            world.Hero.SetNextAction(new LootItemsFromTileAction(new List<Item>(itemContainer.Items), performerPosition));
            return;
        } else if (itemContainer.Items.Count > 1)
        {
            rootScreen.OpenLootScreen(performerPosition);
        }
    }

}