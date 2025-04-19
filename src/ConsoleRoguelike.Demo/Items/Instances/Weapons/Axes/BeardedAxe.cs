using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Axes;

public class BeardedAxe : BaseAxe
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public BeardedAxe(Guid id, 
                      ItemCondition condition, 
                      ItemQuality quality) : base(id,
                                                  condition, 
                                                  quality, 
                                                  1.3f,
                                                  75,
                                                  _bodyParts,
                                                  62,
                                                  36)
    {

    }
}