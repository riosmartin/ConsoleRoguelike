using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;

public class Pugio : BaseDagger
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public Pugio(Guid id,
                 ItemCondition condition, 
                 ItemQuality quality) : base(id, 
                                             condition, 
                                             quality, 
                                             0.55f,
                                             27, 
                                             _bodyParts, 
                                             32,
                                             16)
    {

    }
}