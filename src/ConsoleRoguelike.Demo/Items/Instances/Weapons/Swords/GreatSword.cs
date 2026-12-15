using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;

public class GreatSword : BaseSword
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand };
    public override bool IsTwoHanded => true;

    public GreatSword(Guid id,
                      ItemCondition condition, 
                      ItemQuality quality,
                      Material material) : base(id, 
                                                  condition,
                                                  quality,
                                                  material,
                                                  2.4f,
                                                  142,
                                                  _bodyParts,
                                                  120,
                                                  72)
    {

    }
}