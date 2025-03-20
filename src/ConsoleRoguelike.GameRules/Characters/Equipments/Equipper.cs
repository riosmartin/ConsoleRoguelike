using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Characters.Equipments;

public interface Equipper
{
    //TODO : Add hit chances and damage multipliers?
    public BodyPart? LocateEquipment(Equipment equipment);
    public bool CanEquip(Item item, BodyPart bodyPart);
    public Item GetEquipment(BodyPart bodyPart);
    public void EquipItem(Item item, BodyPart bodyPart, EventBag eventBag);
    public void UnequipItem(BodyPart bodyPart, EventBag eventBag);
}