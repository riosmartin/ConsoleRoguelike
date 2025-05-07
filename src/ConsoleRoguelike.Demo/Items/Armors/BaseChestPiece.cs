using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Armors;

public abstract class BaseChestPiece : BaseEquipment
{
    public BaseChestPiece(Guid id, 
                          ItemCondition condition, 
                          ItemQuality quality, 
                          float weight,
                          int baseValue,
                          ItemCategory itemCategory) : base(id, itemCategory, condition, quality, weight, baseValue, new BodyPart[] { BodyPart.Chest })
    {

    }
}