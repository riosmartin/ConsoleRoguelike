using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Shared;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Trades;

public abstract class TradeStand : Trader, TileInhabitant
{
    private readonly ItemContainer _wares;
    private readonly ResourceI _hp;
    private readonly Trader _owner;
    public Guid Id { get; private set; }
    public bool BlocksVision => false;
    public bool AllowsItemBeneath => false;
    public float Bartering => _owner.Bartering;
    public int Gold => _owner.Gold;
    public int StealthDetection => _owner.StealthDetection;

    protected TradeStand(Guid id, ItemContainer wares, ResourceI hp, Trader owner)
    {
        Id = id;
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
            List<Item> wares = new List<Item>(_wares.Items);
            foreach (Item item in wares)
            {
                _wares.RemoveItem(item);
                world.CurrentMap.AddItem(item, position, eventBag);
            }

        }
        return new AttackResult(attack.Damage);
    }

    public bool CanBeAttacked()
    {
        return _hp.CurrentValue > 0;
    }

    public int GetResistance(Resistance resistance)
    {
        if (resistance == Resistance.Phantasmal)
            return int.MaxValue;
        return 0;
    }
}