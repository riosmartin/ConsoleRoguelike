using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class DropItemsAction : CharacterAction
{
    public Dictionary<CharacterResource, int> ActionCosts { get; }
    public List<Item> Items { get; private set; }

    public DropItemsAction(List<Item> items)
    {
        ActionCosts = new Dictionary<CharacterResource, int>() { { CharacterResource.Sp, 1} };
        Items = items;
    }

    public void Perform(Character performer, GameState gameState, EventBag eventBag)
    {
        Point performerPosition = gameState.CurrentMap.GetInhabitantPosition(performer);
        foreach(Item item in Items)
        {
            performer.Inventory.RemoveItem(item);
            gameState.CurrentMap.AddItem(item, performerPosition, eventBag);
            eventBag.AddEvent(new CharacterDroppedItemEvent(performer, item, performerPosition));
        }
        
    }

    public ActionResult Validate(Character performer, GameState gameState)
    {
        foreach (Item item in Items)
        {
            if (!performer.Inventory.Contains(item))
                return new ItemNotFoundResult(item);
        }
        

        return new SuccessfulActionResult();
    }
}