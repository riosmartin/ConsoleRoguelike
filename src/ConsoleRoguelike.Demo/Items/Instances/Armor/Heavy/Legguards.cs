using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Jewelries;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Heavy;

public class Legguards : BaseHeavyArmor
{
    public Legguards(Guid id, 
                     ItemCondition condition, 
                     ItemQuality quality, 
                     Material material) : base(id, condition, quality, 4.5f, 185, new BodyPart[] { BodyPart.Legs }, material, 30)
    {

    }
}