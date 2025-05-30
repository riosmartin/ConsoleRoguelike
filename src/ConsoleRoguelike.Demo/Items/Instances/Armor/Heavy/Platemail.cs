using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Jewelries;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Armor.Heavy;

public class Platemail : BaseHeavyArmor
{
    public Platemail(Guid id, 
                     ItemCondition condition, 
                     ItemQuality quality, 
                     Material material) : base(id, condition, quality, 6, 250, new BodyPart[] { BodyPart.Chest }, material, 40)
    {

    }
}