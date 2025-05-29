using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Light;

public class Coif : BaseLightArmor
{
    public Coif(Guid id, 
                ItemCondition condition, 
                ItemQuality quality, 
                Fabric fabric) : base(id, condition, quality, 0.5f, 50, new BodyPart[] { BodyPart.Feet }, fabric, 6)
    {

    }
}