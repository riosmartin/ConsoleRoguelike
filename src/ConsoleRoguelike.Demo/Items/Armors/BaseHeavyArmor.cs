using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.Demo.Items.Armors;

public abstract class BaseHeavyArmor : BaseEquipment, MadeOfMaterial, Armor
{
    protected override bool HasNewIntrinsicModifiers => true;
    private readonly int _basePhysicalResistance;
    public Material Material { get; private set; }

    public BaseHeavyArmor(Guid id, 
                          ItemCondition condition, 
                          ItemQuality quality, 
                          float weight,
                          int baseValue,
                          BodyPart[] bodyParts,
                          Material material,
                          int basePhysicalResistance, ItemCategory category = ItemCategory.ArmorHeavy) : base(id, 
                                                             category,
                                                             condition, 
                                                             quality, 
                                                             weight, 
                                                             baseValue, 
                                                             bodyParts)
    {
        _basePhysicalResistance = basePhysicalResistance;
        Material = material;
        AlterBaseValue((int)(BaseValue * (Material.GetMaterialMultiplier() - 1f)));
    }

    public int GetResistance(Resistance resistance)
    {
        if (resistance is Resistance.Physical)
            return GetAdjustedValue((int)(_basePhysicalResistance * Material.GetMaterialMultiplier()));
        return 0;
    }

    /// <summary>
    /// The material is a constructor argument.
    /// </summary>
    public override void CaptureState(StateWriter writer)
    {
        base.CaptureState(writer);
        writer.Write("material", Material);
    }
}
