using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Daggers;

public class Cinquedea : BaseDagger
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public Cinquedea(Guid id,
                     ItemCondition condition,
                     ItemQuality quality,
                     Material material) : base(id,
                                                 condition,
                                                 quality,
                                                 material,
                                                 0.75f,
                                                 39,
                                                 _bodyParts,
                                                 35,
                                                 18)
    {

    }
}