using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.GameRules.Trades;

public class ShopTradeStand : Trader, TileInhabitant
{
    private readonly ItemContainer _wares;
    private readonly ResourceI _hp;
    private readonly Trader _owner;
    public Guid Id { get; private set; }
    public bool BlocksVision => false;
    public bool AllowsItemBeneath => false;
    public int Bartering => _owner.Bartering;
    public int Gold => _owner.Gold;

    public ShopTradeStand(ItemContainer wares, ResourceI hp, Trader owner)
    {
        _wares = wares;
        _hp = hp;
        _owner = owner;
    }

    public void AddItem(Item item)
    {
        _wares.AddItem(item);
    }
    public void RemoveItem(Item item)
    {
        _wares.RemoveItem(item);
    }

    public List<Item> GetItems()
    {
        return new List<Item>(_wares.Items);
    }

    public void AlterGold(int delta, EventBag eventBag)
    {
        _owner.AlterGold(delta, eventBag);
    }

    public bool HasItem(Item item)
    {
        return _wares.Contains(item);
    }

    public AttackResult ReceiveAttack(Attack attack, World world, EventBag eventBag)
    {
        _hp.AlterCurrentValue(-attack.Damage);
        if (_hp.CurrentValue == 0)
        {
            Point position = world.CurrentMap.GetInhabitantPosition(this);
            world.CurrentMap.RemoveInhabitant(this);
            foreach (Item item in _wares.Items)
            {
                world.CurrentMap.AddItem(item, position, eventBag);
            }

        }
        return new AttackResult(attack.Damage);
    }
}