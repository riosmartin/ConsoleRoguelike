using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class PlateArmor : BaseArmor
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.Chest };

    public PlateArmor(ItemCondition condition, ItemQuality quality) : base(Guid.NewGuid(), ItemCategory.ArmorLight, condition, quality, 4, 75, _bodyParts, 25)
    {

    }
}