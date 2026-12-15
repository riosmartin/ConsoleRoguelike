using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Conversations;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters;

public abstract class BaseHumanoid : BaseCharacter, Humanoid
{
    private readonly Dictionary<BodyPart, Item> _equipment;
    private readonly ItemContainer _inventory;
    public int Gold { get; private set; }
    public float Bartering => GetStat(CharacterStat.Bartering);
    public int StealthDetection => (int)GetStat(CharacterStat.StealthDetection);

    protected BaseHumanoid(Guid id, string name, int maxHp, int maxSp, Conversation conversation) : base(id, name, maxHp, maxSp, conversation)
    {
        _equipment = new Dictionary<BodyPart, Item>();
        foreach (BodyPart bodyPart in Enum.GetValues(typeof(BodyPart)))
        {
            _equipment[bodyPart] = null;
        }
        _inventory = new ItemContainer();
    }

    public override void CaptureState(StateWriter writer)
    {
        base.CaptureState(writer);
        writer.Write("gold", Gold);
        writer.Write("inventory", _inventory.Items);
        writer.Write("equipment", _equipment);
    }

    /// <summary>
    /// The equipped items are set directly: their mutators are already part of the captured stats.
    /// </summary>
    public override void RestoreState(StateReader reader)
    {
        base.RestoreState(reader);
        Gold = reader.Read<int>("gold");
        _inventory.Items.Clear();
        _inventory.Items.AddRange(reader.Read<List<Item>>("inventory"));
        foreach (KeyValuePair<BodyPart, Item> slot in reader.Read<Dictionary<BodyPart, Item>>("equipment"))
        {
            _equipment[slot.Key] = slot.Value;
        }
    }

    public override int GetResistance(Resistance resistance)
    {
        int resistanceValue = 0;
        switch (resistance)
        {
            case Resistance.Physical:
                resistanceValue = (int)GetStat(CharacterStat.PhysicalResistance);
                break;
            case Resistance.Magical:
                resistanceValue = (int)GetStat(CharacterStat.MagicalResistance);
                break;
            case Resistance.Phantasmal:
                resistanceValue = (int)GetStat(CharacterStat.PhantasmalResistance);
                break;
        }

        foreach(Armor armor in _equipment.Values.Where(x => x is not null && x is Armor).Cast<Armor>())
        {
            resistanceValue += armor.GetResistance(resistance);
        }

        return resistanceValue;
    }

    public void AlterGold(int delta, EventBag eventBag)
    {
        Gold += delta;
        eventBag.AddEvent(new CharacterGoldChangedEvent(this, delta));
    }

    public bool HasItem(Item item)
    {
        return _inventory.Contains(item);
    }

    public void AddItem(Item item)
    {
        if (item is GoldPouch goldPouch)
        {
            Gold += goldPouch.Value;
            return;
        }

        _inventory.AddItem(item);
    }

    public void RemoveItem(Item item)
    {
        _inventory.RemoveItem(item);
    }

    public List<Item> GetItems()
    {
        return new List<Item>(_inventory.Items);
    }

    public virtual List<Item> GetItemsForSale()
    {
        return GetItems();
    }

    public virtual List<Item> GetStealableItems()
    {
        return GetItems();
    }

    public virtual bool Buys(Item item)
    {
        return true;
    }

    public virtual bool RefusesService(Character customer, World world)
    {
        return false;
    }

    public BodyPart? LocateEquipment(Equipment equipment)
    {
        foreach (BodyPart bodyPart in equipment.BodyParts)
        {
            Item equippedItem = GetEquipment(bodyPart);
            if (equippedItem is not null && equippedItem.Id == ((Item)equipment).Id)
                return bodyPart;
        }
        return null;
    }

    public bool CanEquip(Item item, BodyPart bodyPart)
    {
        //TODO : See item equipping restrictions
        return true;
    }

    public Item GetEquipment(BodyPart bodyPart)
    {
        return _equipment[bodyPart];
    }

    /// <summary>
    /// An item that is equipped in another slot moves to this one, so it is never in two.
    /// </summary>
    public void EquipItem(Item item, BodyPart bodyPart, EventBag eventBag)
    {
        if (item is not Equipment equippableItem)
            throw new Exception($"Tried equipping a non equippable item ({item.GetType()})");

        if (!equippableItem.BodyParts.Any(x => x == bodyPart))
            throw new Exception($"Tried equipping an item in an incompatible slot ({item.GetType()} in {bodyPart})");

        this.UnequipIfEquipped(item, eventBag);
        foreach (BodyPart slot in this.GetSlotsInTheWay(equippableItem, bodyPart))
        {
            UnequipItem(slot, eventBag);
        }

        equippableItem.OnEquipped(this, eventBag);
        _equipment[bodyPart] = item;
        eventBag.AddEvent(new CharacterEquippedItemEvent(this, item, bodyPart));
    }
    public void UnequipItem(BodyPart bodyPart, EventBag eventBag)
    {
        if (_equipment[bodyPart] is null)
            throw new Exception($"Tried unequipping a null equipped item on {bodyPart}");

        Item item = _equipment[bodyPart];
        Equipment equippableItem = (Equipment)item;

        equippableItem.OnUnequipped(this, eventBag);
        _equipment[bodyPart] = null;
        eventBag.AddEvent(new CharacterUnequippedItemEvent(this, item, bodyPart));
    }

    public override CharacterAction GetAction(World world)
    {
        throw new NotImplementedException();
    }

    protected override void OnBeforeDying(World world, EventBag eventBag)
    {
        Point performerPosition = world.CurrentMap.GetInhabitantPosition(this);
        List<Item> items = new List<Item>(_inventory.GetItems());
        foreach (Item item in items)
        {
            RemoveItem(item);
            world.CurrentMap.AddItem(item, performerPosition, eventBag);
        }

        if (items.Any())
            eventBag.AddEvent(new CharacterDroppedItemsEvent(this, items, performerPosition));
    }

    public override List<Attack> GetMeleeAttacks(Attackable target)
    {
        List<Attack> attacks = new List<Attack>();
        
        if (_equipment[BodyPart.MainHand] is not null && _equipment[BodyPart.MainHand] is MeleeWeapon mainHandWeapon)
            attacks.Add(mainHandWeapon.GetMeleeAttack(this, target));
            
        if (_equipment[BodyPart.OffHand] is not null && _equipment[BodyPart.OffHand] is MeleeWeapon offHandWeapon)
            attacks.Add(offHandWeapon.GetMeleeAttack(this, target));

        if (!attacks.Any())
            attacks.Add(GetUnarmedAttack(target));

        return attacks;
    }

    public override List<Attack> GetRangedAttacks(Attackable target)
    {
        List<Attack> attacks = new List<Attack>();

        if (_equipment[BodyPart.MainHand] is not null && _equipment[BodyPart.MainHand] is RangedWeapon mainHandWeapon)
            attacks.Add(mainHandWeapon.GetRangedAttack(this, target));

        if (_equipment[BodyPart.OffHand] is not null && _equipment[BodyPart.OffHand] is RangedWeapon offHandWeapon)
            attacks.Add(offHandWeapon.GetRangedAttack(this, target));

        return attacks;
    }

    public override int GetRangedAttacksCost()
    {
        int spCost = 0;

        if (_equipment[BodyPart.MainHand] is not null && _equipment[BodyPart.MainHand] is RangedWeapon mainHandWeapon)
            spCost += mainHandWeapon.GetRangedSpCost(this);

        if (_equipment[BodyPart.OffHand] is not null && _equipment[BodyPart.OffHand] is RangedWeapon offHandWeapon)
            spCost += offHandWeapon.GetRangedSpCost(this);

        return spCost;
    }

    public override int GetMeleeAttacksCost()
    {
        int spCost = 0;

        if (_equipment[BodyPart.MainHand] is not null && _equipment[BodyPart.MainHand] is MeleeWeapon mainHandWeapon)
            spCost += mainHandWeapon.GetMeleeSpCost(this);

        if (_equipment[BodyPart.OffHand] is not null && _equipment[BodyPart.OffHand] is MeleeWeapon offHandWeapon)
            spCost += offHandWeapon.GetMeleeSpCost(this);

        if (spCost == 0)
            spCost = 25;

        return spCost;
    }

    private Attack GetUnarmedAttack(Attackable target)
    {
        return new Attack(this, AttackType.Melee, DamageType.Physical, 1, 100, 0, null);
    }
}