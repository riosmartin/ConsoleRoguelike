using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.Demo.Items.Armors;

public abstract class BaseLightArmor : BaseEquipment, MadeOfFabric, Armor
{
    protected override bool HasNewIntrinsicModifiers => true;
    private readonly int _basePhysicalResistance;
    public Fabric Fabric { get; private set; }

    public BaseLightArmor(Guid id, 
                          ItemCondition condition, 
                          ItemQuality quality, 
                          float weight,
                          int baseValue,
                          BodyPart[] bodyParts,
                          Fabric fabric,
                          int basePhysicalResistance, ItemCategory category = ItemCategory.ArmorLight) : base(id, 
                                                             category,
                                                             condition, 
                                                             quality, 
                                                             weight, 
                                                             baseValue, 
                                                             bodyParts)
    {

        _basePhysicalResistance = basePhysicalResistance;
        Fabric = fabric;
        AlterBaseValue((int)(BaseValue * (Fabric.GetFabricMultiplier() - 1f)));
    }

    public int GetResistance(Resistance resistance)
    {
        if (resistance is Resistance.Physical) 
            return GetAdjustedValue((int)(_basePhysicalResistance * Fabric.GetFabricMultiplier()));
        return 0;
    }

    /// <summary>
    /// The fabric is a constructor argument.
    /// </summary>
    public override void CaptureState(StateWriter writer)
    {
        base.CaptureState(writer);
        writer.Write("fabric", Fabric);
    }
}
