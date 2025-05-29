using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Armors;

public abstract class BaseLightArmor : BaseEquipment, MadeOfFabric
{
    public int BasePhysicalResistance { get; private set; }
    public Fabric Fabric { get; private set; }

    public BaseLightArmor(Guid id, 
                          ItemCondition condition, 
                          ItemQuality quality, 
                          float weight,
                          int baseValue,
                          BodyPart[] bodyParts,
                          Fabric fabric,
                          int basePhysicalResistance) : base(id, 
                                                             ItemCategory.ArmorLight,
                                                             condition, 
                                                             quality, 
                                                             weight, 
                                                             baseValue, 
                                                             bodyParts)
    {
        BasePhysicalResistance = basePhysicalResistance;
        Fabric = fabric;
        AddCharacterMutator(new StatMutator(CharacterStat.PhysicalResistance, (int)(basePhysicalResistance * Fabric.GetFabricMultiplier())));
        AlterBaseValue((int)(BaseValue * Fabric.GetFabricMultiplier()));
    }
}