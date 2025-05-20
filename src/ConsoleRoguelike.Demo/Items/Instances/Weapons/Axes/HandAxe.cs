using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Axes;

public class HandAxe : BaseAxe
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public HandAxe(Guid id, 
                   ItemCondition condition, 
                   ItemQuality quality,
                   Material material) : base(id,
                                               condition, 
                                               quality, 
                                               material,
                                               1.2f,
                                               68,
                                               _bodyParts,
                                               56,
                                               32)
    {

    }
}