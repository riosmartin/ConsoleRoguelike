using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Axes;

public class Labrys : BaseAxe
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand };
    public override bool IsTwoHanded => true;

    public Labrys(Guid id, 
                  ItemCondition condition, 
                  ItemQuality quality,
                  Material material) : base(id,
                                              condition, 
                                              quality, 
                                              material,
                                              3.5f,
                                              219,
                                              _bodyParts,
                                              160,
                                              100)
    {

    }
}