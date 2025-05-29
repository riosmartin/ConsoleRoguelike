using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Light;

public class Vest : BaseLightArmor
{
    public Vest(Guid id, 
                ItemCondition condition, 
                ItemQuality quality, 
                Fabric fabric) : base(id, condition, quality, 2, 100, new BodyPart[] { BodyPart.Chest }, fabric, 12)
    {

    }
}