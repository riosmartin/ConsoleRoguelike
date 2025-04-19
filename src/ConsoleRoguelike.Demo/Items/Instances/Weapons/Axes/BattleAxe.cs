using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Axes;

public class BattleAxe : BaseAxe
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public BattleAxe(Guid id, 
                     ItemCondition condition, 
                     ItemQuality quality) : base(id,
                                                 condition, 
                                                 quality, 
                                                 1.8f,
                                                 107,
                                                 _bodyParts,
                                                 74,
                                                 44)
    {

    }
}