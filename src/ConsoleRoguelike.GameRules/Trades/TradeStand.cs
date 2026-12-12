using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Shared;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Trades;

public abstract class TradeStand : Trader, TileInhabitant, Restorable
{
    private readonly ItemContainer _wares;
    private ResourceI _hp;
    public Guid Id { get; private set; }
    public Trader Owner { get; }
    public bool BlocksVision => false;
    public bool AllowsItemBeneath => false;
    public float Bartering => Owner.Bartering;
    public int Gold => Owner.Gold;
    public int StealthDetection => Owner.StealthDetection;

    protected TradeStand(Guid id, ItemContainer wares, ResourceI hp, Trader owner)
    {
        Id = id;
        _wares = wares;
        _hp = hp;
        Owner = owner;
    }

    /// <summary>
    /// The owner and the wares are also constructor arguments.
    /// </summary>
    public virtual void CaptureState(StateWriter writer)
    {
        writer.Write("owner", Owner);
        writer.Write("wares", _wares);
        writer.Write("hp", _hp);
    }

    public virtual void RestoreState(StateReader reader)
    {
        _wares.Items.Clear();
        _wares.Items.AddRange(reader.Read<ItemContainer>("wares").Items);
        _hp = reader.Read<ResourceI>("hp");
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
        Owner.AlterGold(delta, eventBag);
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