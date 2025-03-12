using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class PickUpItemAction : CharacterAction
{
    public Dictionary<CharacterResource, int> ActionCosts { get; }
    public Item Item { get; private set; }

    public PickUpItemAction(Item item)
    {
        ActionCosts = new Dictionary<CharacterResource, int>() { { CharacterResource.Sp, 1} };
        Item = item;
    }

    public void Perform(Character performer, GameState gameState, EventBag eventBag)
    {
        Point performerPosition = gameState.CurrentMap.GetInhabitantPosition(performer);
        performer.Inventory.AddItem(Item);
        gameState.CurrentMap.RemoveItem(Item, performerPosition, eventBag);
        eventBag.AddEvent(new CharacterPickedUpItemEvent(performer, Item, performerPosition));
    }

    public ActionResult Validate(Character performer, GameState gameState)
    {
        Point performerPosition = gameState.CurrentMap.GetInhabitantPosition(performer);
        ItemContainer itemContainer = gameState.CurrentMap.GetItemContainerAt(performerPosition);
        
        if (itemContainer is null)
            return new ItemNotFoundResult(Item);

        if (!itemContainer.Contains(Item))
            return new ItemNotFoundResult(Item);

        return new SuccessfulActionResult();
    }
}