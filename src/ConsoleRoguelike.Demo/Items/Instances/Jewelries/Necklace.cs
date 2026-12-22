using ConsoleRoguelike.Demo.Items.Jewelries;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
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
                                              22)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.CriticalProtection, 10 * material.GetMaterialMultiplier()));
    }
}

