using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;

public class Stiletto : BaseDagger
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public Stiletto(Guid id,
                    ItemCondition condition, 
                    ItemQuality quality) : base(id, 
                                                condition, 
                                                quality, 
                                                0.25f,
                                                12, 
                                                _bodyParts, 
                                                26,
                                                12)
    {

    }
}