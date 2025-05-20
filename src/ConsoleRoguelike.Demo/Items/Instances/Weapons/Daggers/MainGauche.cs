using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Daggers;

public class MainGauche : BaseDagger
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public MainGauche(Guid id,
                      ItemCondition condition,
                      ItemQuality quality,
                      Material material) : base(id,
                                                  condition,
                                                  quality,
                                                  material,
                                                  0.95f,
                                                  50,
                                                  _bodyParts,
                                                  38,
                                                  20)
    {

    }
}