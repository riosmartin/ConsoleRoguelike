using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Jewelries;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Heavy;

public class Gauntlets : BaseHeavyArmor
{
    public Gauntlets(Guid id, 
                     ItemCondition condition, 
                     ItemQuality quality, 
                     Material material) : base(id, condition, quality, 1.5f, 65, new BodyPart[] { BodyPart.Hands }, material, 10)
    {

    }
}