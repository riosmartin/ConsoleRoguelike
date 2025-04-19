using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;

public class Scimitar : BaseSword
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public Scimitar(Guid id, ItemCondition condition, ItemQuality quality) : base(id, condition, quality, 1.3f, 74, _bodyParts, 56, 32)
    {

    }
}