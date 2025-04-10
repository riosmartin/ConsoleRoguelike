using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class LongSword : BaseSword
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public LongSword(Guid id, 
                     ItemCondition condition, 
                     ItemQuality quality) : base(id, condition, quality, 1, 50, _bodyParts, 60, 25)
    {

    }

}