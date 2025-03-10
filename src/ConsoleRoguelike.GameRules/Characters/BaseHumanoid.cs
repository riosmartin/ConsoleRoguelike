using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.GameRules.Characters;

public abstract class BaseHumanoid : BaseCharacter, Humanoid
{
    private readonly Dictionary<BodyPart, Item> _equipment;
    protected BaseHumanoid(string name, ResourceI hp, ResourceI mp, ResourceI sp, ResourceI food) : base(name, hp, mp, sp, food)
    {
        _equipment = new Dictionary<BodyPart, Item>();
        foreach (BodyPart bodyPart in Enum.GetValues(typeof(BodyPart)))
        {
            _equipment[bodyPart] = null;
        }
    }

    public Item GetEquipment(BodyPart bodyPart)
    {
        return _equipment[bodyPart];
    }

    public void EquipItem(Item item, BodyPart bodyPart, EventBag eventBag)
    {
        if (item is not Equippable equippableItem)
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
        Equippable equippableItem = (Equippable)item;

        equippableItem.OnUnequipped(this, eventBag);
        _equipment[bodyPart] = null;
        eventBag.AddEvent(new CharacterUnequippedItemEvent(this, item, bodyPart));
    }

    public override CharacterAction GetAction(GameState gameState)
    {
        throw new NotImplementedException();
    }

    public override Attack GetMeleeAttack()
    {
        Attack attack = new Attack(0);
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
        return new Attack(1);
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