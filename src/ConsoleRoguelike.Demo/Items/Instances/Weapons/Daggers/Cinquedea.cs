using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;

public class Cinquedea : BaseDagger
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public Cinquedea(Guid id,
                     ItemCondition condition, 
                     ItemQuality quality) : base(id, 
                                                 condition, 
                                                 quality,
                                                  0.75f,
                                                  39,
                                                  _bodyParts,
                                                  35,
                                                  18)
    {

    }
}