using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Light;

public class Gloves : BaseLightArmor
{
    public Gloves(Guid id, 
                  ItemCondition condition, 
                  ItemQuality quality, 
                  Fabric fabric) : base(id, condition, quality, 0.5f, 25, new BodyPart[] { BodyPart.Hands }, fabric, 3)
    {

    }
}