using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.Demo.Items;

public class LeatherArmor : BaseEquipment, Item, Armor
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.Chest };
    public int ArmorValue { get; private set; }
    public override BodyPart[] BodyParts => _bodyParts;

    public LeatherArmor() : base(Guid.NewGuid(), new ResourceI(100, 100, false), 100, 4, 75)
    {
        ArmorValue = 4;
    }
}