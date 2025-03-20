using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class LootItemsFromTileAction : CharacterAction
{
    public Dictionary<CharacterResource, int> ActionCosts { get; private set; }
    public List<Item> Items { get; private set; }
    public Point Position { get; private set; }

    public LootItemsFromTileAction(List<Item> items, Point position)
    {
        ActionCosts = new Dictionary<CharacterResource, int>() { { CharacterResource.Sp, 1 } };
        Items = items ?? throw new ArgumentNullException(nameof(items));
        Position = position;
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        foreach (Item item in Items)
        {
            world.CurrentMap.RemoveItem(item, Position, eventBag);
            performer.AddItem(item);
        }
        eventBag.AddEvent(new CharacterLootedItemsFromTileEvent(performer, Items));
    }

    public ActionResult Validate(Character performer, World world)
    {
        if (Items.Count == 0)
            return new InvalidActionResult("Tried looting 0 items");

        ItemContainer container = world.CurrentMap.GetItemContainerAt(Position);

        if (container is null)
            return new ItemContainerNotFoundResult(Position);

        foreach (Item item in Items)
        {
            if (!container.Contains(item))
                return new ItemNotFoundResult(item);
        }
        
        return new SuccessfulActionResult();
    }
}