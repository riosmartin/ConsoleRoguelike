using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Daggers;

public class Rondel : BaseDagger
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public Rondel(Guid id,
                  ItemCondition condition,
                  ItemQuality quality,
                  Material material) : base(id,
                                              condition,
                                              quality,
                                              material,
                                              0.4f,
                                              19,
                                              _bodyParts,
                                              29,
                                              14)
    {

    }
}