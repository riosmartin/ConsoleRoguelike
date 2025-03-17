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

    public void Execute(GameState gameState, MainScreen mainScreen)
    {
        Point performerPosition = gameState.CurrentMap.GetInhabitantPosition(gameState.Hero);
        ItemContainer itemContainer = gameState.CurrentMap.GetItemContainerAt(performerPosition);
        
        if (itemContainer is null)
            return;

        if (itemContainer.Items.Count == 1)
        {
            gameState.Hero.SetNextAction(new LootItemsFromTileAction(itemContainer.Items, performerPosition));
            return;
        } else if (itemContainer.Items.Count > 1)
        {
            mainScreen.Open
        }
    }

}