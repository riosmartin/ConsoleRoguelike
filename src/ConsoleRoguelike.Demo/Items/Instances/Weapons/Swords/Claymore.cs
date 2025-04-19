using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;

public class Claymore : BaseSword
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public Claymore(Guid id,
                    ItemCondition condition, 
                    ItemQuality quality) : base(id, 
                                                condition,
                                                quality,
                                                3.2f,
                                                192,
                                                _bodyParts,
                                                140,
                                                87)
    {

    }
}