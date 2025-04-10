using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items;

public class BaseArmor : BaseEquipment, Item, Armor
{
    public int ArmorValue { get; private set; }
    public BaseArmor(Guid id, 
                     ItemCategory itemCategory, 
                     ItemCondition condition, 
                     ItemQuality quality, 
                     float weight, 
                     int baseValue, 
                     BodyPart[] bodyParts,
                     int baseArmor) : base(id, itemCategory, condition, quality, weight, baseValue, bodyParts)
    {
        ArmorValue = baseArmor;
    }

    public void AlterArmorValue(int delta, EventBag eventBag)
    {
        ArmorValue += delta;
    }
}