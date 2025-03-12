using ConsoleRoguelike.GameRules;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Commands;

public class PickUpItemCommand : Command
{
    public PickUpItemCommand()
    {
        
    }

    public CharacterAction GetAction(Character performer, GameState gameState)
    {
        Point performerPosition = gameState.CurrentMap.GetInhabitantPosition(performer);
        ItemContainer itemContainer = gameState.CurrentMap.GetItemContainerAt(performerPosition);
        if (itemContainer is null)
            return null;

        return new PickUpItemAction(itemContainer.GetItems().First());
    }

}