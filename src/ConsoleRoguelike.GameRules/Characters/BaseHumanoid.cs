using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters;

public abstract class BaseHumanoid : BaseCharacter, Humanoid
{
    private readonly Dictionary<BodyPart, Item> _equipment;
    private ItemContainer _inventory;
    public int Gold { get; private set; }

    public List<BodyPart> AttackableBodyParts => throw new NotImplementedException();

    public int Bartering => GetSkill(CharacterSkill.Persuasion);

    protected BaseHumanoid(string name, int maxHp, int maxSp) : base(name, maxHp, maxSp)
    {
        _equipment = new Dictionary<BodyPart, Item>();
        foreach (BodyPart bodyPart in Enum.GetValues(typeof(BodyPart)))
        {
            _equipment[bodyPart] = null;
        }
        Gold = 123;
        _inventory = new ItemContainer();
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

    public void EquipItem(Item item, BodyPart bodyPart, EventBag eventBag)
    {
        if (item is not Equipment equippableItem)
            throw new Exception($"Tried equipping a non equippable item ({item.GetType()})");

        if (!equippableItem.BodyParts.Any(x => x == bodyPart))
            throw new Exception($"Tried equipping an item in an incompatible slot ({item.GetType()} in {bodyPart})");

        if (_equipment[bodyPart] is not null)
            UnequipItem(bodyPart, eventBag);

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

    public override Attack GetMeleeAttack()
    {
        Attack attack = new Attack(0, DamageType.Physical);
        bool hasMainHandAttack = false;
        bool hasOffHandAttack = false;
        
        if (_equipment[BodyPart.MainHand] is not null && _equipment[BodyPart.MainHand] is MeleeWeapon)
        {
            hasMainHandAttack = true;
            attack.AddAttack(((MeleeWeapon)_equipment[BodyPart.MainHand]).GetMeleeAttack());
        }
            

        if (_equipment[BodyPart.OffHand] is not null && _equipment[BodyPart.OffHand] is MeleeWeapon)
        {
            attack.AddAttack(((MeleeWeapon)_equipment[BodyPart.OffHand]).GetMeleeAttack());
            hasOffHandAttack = true;
        }

        if (hasMainHandAttack && hasOffHandAttack)
            attack.MultiplyDamage(0.75f);

        if (!hasMainHandAttack && !hasOffHandAttack)
            return GetUnarmedAttack();

        //TODO : Add SP costs to attacks

        return attack;
    }

    private static Attack GetUnarmedAttack()
    {
        return new Attack(1, DamageType.Physical);
    }

    public override Attack GetRangedAttack()
    {
        if (_equipment[BodyPart.MainHand] is not null && _equipment[BodyPart.MainHand] is RangedWeapon rangedWeapon)
        {
            return rangedWeapon.GetRangedAttack();
        }
        return null;
    }
}