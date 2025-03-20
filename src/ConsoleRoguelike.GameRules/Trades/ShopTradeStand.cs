using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.GameRules.Trades;

public class ShopTradeStand : TradeStand
{
    private ItemContainer _wares;
    private ResourceI _hp;
    public Guid Id { get; private set; }
    public Character Owner { get; private set; }
    public bool BlocksVision => false;
    public bool AllowsItemBeneath => false;

    public ShopTradeStand(ItemContainer wares, ResourceI hp, Character owner)
    {
        _wares = wares;
        _hp = hp;
        Owner = owner;
    }

    public void AddItem(Item item)
    {
        _wares.AddItem(item);
    }
    public void RemoveItem(Item item)
    {
        _wares.RemoveItem(item);
    }

    public List<Item> GetWares()
    {
        return new List<Item>(_wares.Items);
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

    public bool Contains(Item item)
    {
        return _wares.Contains(item);
    }
}