using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class DropItemAction : CharacterAction
{
    public Dictionary<CharacterResource, int> ActionCosts { get; }
    public Item Item { get; private set; }

    public DropItemAction(Item item)
    {
        ActionCosts = new Dictionary<CharacterResource, int>() { { CharacterResource.Sp, 1} };
        Item = item;
    }

    public void Perform(Character performer, GameState gameState, EventBag eventBag)
    {
        Point performerPosition = gameState.CurrentMap.GetInhabitantPosition(performer);
        performer.Inventory.RemoveItem(Item);
        gameState.CurrentMap.AddItem(Item, performerPosition, eventBag);
        eventBag.AddEvent(new CharacterDroppedItemEvent(performer, Item, performerPosition));
    }

    public ActionResult Validate(Character performer, GameState gameState)
    {
        if (!performer.Inventory.Contains(Item))
            return new ItemNotFoundResult(Item);

        return new SuccessfulActionResult();
    }
}