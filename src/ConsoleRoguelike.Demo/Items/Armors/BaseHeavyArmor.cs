using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Armors;

public abstract class BaseHeavyArmor : BaseEquipment, MadeOfMaterial, Armor
{
    private readonly int _basePhysicalResistance;
    public Material Material { get; private set; }

    public BaseHeavyArmor(Guid id, 
                          ItemCondition condition, 
                          ItemQuality quality, 
                          float weight,
                          int baseValue,
                          BodyPart[] bodyParts,
                          Material material,
                          int basePhysicalResistance) : base(id, 
                                                             ItemCategory.ArmorHeavy,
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
}