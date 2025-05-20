using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;

public class BroadSword : BaseSword
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public BroadSword(Guid id, 
                      ItemCondition condition, 
                      ItemQuality quality,
                      Material material) : base(id,
                                                  condition, 
                                                  quality,
                                                  material,
                                                  1.4f,
                                                  81, 
                                                  _bodyParts, 
                                                  64,
                                                  37)
    {

    }
}