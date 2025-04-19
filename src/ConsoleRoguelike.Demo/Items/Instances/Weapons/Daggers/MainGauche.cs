using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;

public class MainGauche : BaseDagger
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public MainGauche(Guid id,
                      ItemCondition condition, 
                      ItemQuality quality) : base(id, 
                                                  condition, 
                                                  quality,
                                                  0.95f,
                                                  50,
                                                  _bodyParts,
                                                  38,
                                                  20)
    {

    }
}