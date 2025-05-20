using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Daggers;

public class Stiletto : BaseDagger
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public Stiletto(Guid id,
                    ItemCondition condition,
                    ItemQuality quality,
                    Material material) : base(id,
                                                condition,
                                                quality,
                                                material,
                                                0.25f,
                                                12,
                                                _bodyParts,
                                                26,
                                                12)
    {

    }
}