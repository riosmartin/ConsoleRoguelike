using ConsoleRoguelike.Demo.Events;
using ConsoleRoguelike.Demo.Inhabitants.Banking;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters.Actions;

public class DepositItemsAction : CharacterAction
{
    public List<Item> Items { get; }
    public BankVault Vault { get; }

    public DepositItemsAction(List<Item> items, BankVault vault)
    {
        Items = items ?? throw new ArgumentNullException(nameof(items));
        Vault = vault ?? throw new ArgumentNullException(nameof(vault));
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Humanoid humanoid = (Humanoid)performer;
        foreach (Item item in Items)
        {
            humanoid.UnequipIfEquipped(item, eventBag);
            humanoid.RemoveItem(item);
            Vault.AddItem(item);
        }

        eventBag.AddEvent(new CharacterDepositedItemsEvent(performer, Items));
    }

    public ActionResult Validate(Character performer, World world)
    {
        if (performer is not Humanoid humanoid)
            return new InvalidPerformerResult(performer);

        if (world.IsServiceClosed(Vault))
            return new ShopClosedResult();
        if (!Vault.Serves(performer, world))
            return new InvalidTargetResult();

        foreach (Item item in Items)
        {
            if (!humanoid.HasItem(item))
                return new ItemNotFoundResult(item);
        }

        return new SuccessfulActionResult();
    }

    public bool ConsumesTurn => false;

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int>();
    }
}
