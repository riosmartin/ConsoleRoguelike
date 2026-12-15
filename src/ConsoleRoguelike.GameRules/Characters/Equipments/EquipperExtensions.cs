using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Characters.Equipments;

public static class EquipperExtensions
{
    /// <summary>
    /// For the items that leave their owner, which can't stay equipped on it.
    /// </summary>
    public static void UnequipIfEquipped(this Equipper equipper, Item item, EventBag eventBag)
    {
        if (item is Equipment equipment && equipper.LocateEquipment(equipment) is BodyPart bodyPart)
            equipper.UnequipItem(bodyPart, eventBag);
    }

    /// <summary>
    /// The occupied slots that are emptied to equip it in that one. A two-handed weapon is only in the main hand, but it
    /// occupies both: it needs both empty, and it is in the way of anything going to the off hand.
    /// </summary>
    public static List<BodyPart> GetSlotsInTheWay(this Equipper equipper, Equipment equipment, BodyPart bodyPart)
    {
        List<BodyPart> slots = new List<BodyPart> { bodyPart };
        if (equipment.IsTwoHanded)
            slots.Add(BodyPart.OffHand);
        else if (bodyPart is BodyPart.OffHand && equipper.GetEquipment(BodyPart.MainHand) is Equipment mainHand && mainHand.IsTwoHanded)
            slots.Add(BodyPart.MainHand);

        return slots.Where(x => equipper.GetEquipment(x) is not null).ToList();
    }
}
