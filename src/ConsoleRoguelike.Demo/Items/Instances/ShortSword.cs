using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class ShortSword : BaseSword
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public ShortSword(ItemCondition condition, ItemQuality quality) : base(Guid.NewGuid(), condition, quality, 2, 35, _bodyParts, 40, 16)
    {
        
    }
}