using ConsoleRoguelike.Demo.Items.Jewelries;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Jewelries;

public class Necklace : BaseJewelry
{
    public Necklace(Guid id,
                    ItemCondition condition, 
                    ItemQuality quality, 
                    Material material) : base(id, 
                                              condition, 
                                              quality, 
                                              0.04f, 
                                              300, 
                                              new BodyPart[] { BodyPart.Neck }, 
                                              material,
                                              ItemCategory.Necklace,
                                              25)
    {

    }
}

