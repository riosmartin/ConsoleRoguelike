using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class DropItemsAction : CharacterAction
{
    private const int BaseSpCost = 20;
    public List<Item> Items { get; }

    public DropItemsAction(List<Item> items)
    {
        Items = items;
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Humanoid humanoid = (Humanoid)performer;
        Point performerPosition = world.CurrentMap.GetInhabitantPosition(performer);
        foreach(Item item in Items)
        {
            humanoid.UnequipIfEquipped(item, eventBag);
            humanoid.RemoveItem(item);
            world.CurrentMap.AddItem(item, performerPosition, eventBag);
        }

        eventBag.AddEvent(new CharacterDroppedItemsEvent(humanoid, Items, performerPosition));
    }

    public ActionResult Validate(Character performer, World world)
    {
        if (performer is not Humanoid humanoid)
            return new InvalidPerformerResult(performer);

        foreach (Item item in Items)
        {
            if (!humanoid.HasItem(item))
                return new ItemNotFoundResult(item);
        }

        return new SuccessfulActionResult();
    }

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int> { { CharacterResource.Sp, BaseSpCost } };
    }
}