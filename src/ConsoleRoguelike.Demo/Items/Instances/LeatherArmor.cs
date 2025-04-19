using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class LeatherArmor : BaseArmor
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.Chest };

    public LeatherArmor(Guid id, 
                        ItemCondition condition, 
                        ItemQuality quality) : base(id, ItemCategory.ArmorLight, condition, quality, 4, 75, _bodyParts, 10)
    {

    }
}