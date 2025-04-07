using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class LeatherArmor : BaseEquipment, Item, Armor
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.Chest };
    public int ArmorValue { get; private set; }
    public override BodyPart[] BodyParts => _bodyParts;

    public LeatherArmor(ItemCondition condition, ItemQuality quality) : base(Guid.NewGuid(), ItemCategory.ArmorLight, condition, quality, 4, 75)
    {
        ArmorValue = 4;
    }
}