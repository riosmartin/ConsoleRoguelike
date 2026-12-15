using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Inhabitants.Banking;

/// <summary>
/// The party's stash of items and gold, without limits. It isn't <see cref="GameRules.Shared.Stealable"/> nor anyone's inventory,
/// so it can't be robbed, attacked or dropped.
/// </summary>
public class BankVault : TileInhabitant, ItemCarrier, Restorable
{
    private readonly ItemContainer _items = new ItemContainer();

    public bool BlocksVision => false;

    public bool AllowsItemBeneath => false;

    public Guid Id { get; }
    public int Gold { get; private set; }

    public BankVault(Guid id)
    {
        Id = id;
    }

    //Whoever moves the gold tells it, with the event of its deposit or withdrawal.
    public void AlterGold(int delta, EventBag eventBag)
    {
        Gold += delta;
    }

    public bool HasItem(Item item)
    {
        return _items.Contains(item);
    }

    public void AddItem(Item item)
    {
        _items.AddItem(item);
    }

    public void RemoveItem(Item item)
    {
        _items.RemoveItem(item);
    }

    public List<Item> GetItems()
    {
        return new List<Item>(_items.Items);
    }

    public bool CanBeAttacked()
    {
        return false;
    }

    public AttackResult ReceiveAttack(Attack attack, World world, EventBag eventBag)
    {
        return AttackResult.Ignored;
    }

    public int GetResistance(Resistance resistance)
    {
        return 0;
    }

    public void CaptureState(StateWriter writer)
    {
        writer.Write("gold", Gold);
        writer.Write("items", _items.Items);
    }

    public void RestoreState(StateReader reader)
    {
        Gold = reader.Read<int>("gold");
        _items.Items.Clear();
        _items.Items.AddRange(reader.Read<List<Item>>("items"));
    }
}
