using ConsoleRoguelike.Demo.Items.Jewelries;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Jewelries;

public class Ring : BaseJewelry
{
    public Ring(Guid id,
                ItemCondition condition, 
                ItemQuality quality, 
                Material material) : base(id, 
                                          condition, 
                                          quality, 
                                          0.01f, 
                                          200,
                                          new BodyPart[] { BodyPart.LeftFinger, BodyPart.RightFinger}, 
                                          material, 
                                          ItemCategory.Ring,
                                          15)
    {

    }
}

