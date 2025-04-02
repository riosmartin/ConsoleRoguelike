using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class PlateArmor : BaseEquipment, Item, Armor
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.Chest };
    public int ArmorValue { get; private set; }
    public override BodyPart[] BodyParts => _bodyParts;

    public PlateArmor(int currentCondition, int quality) : base(Guid.NewGuid(), ItemCategory.ArmorHeavy, new ResourceI(currentCondition, 100), quality, 8, 125)
    {
        ArmorValue = 8;
    }
}