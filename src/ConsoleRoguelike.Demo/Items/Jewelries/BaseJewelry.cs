using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Items.Jewelries;

public abstract class BaseJewelry : BaseEquipment, MadeOfMaterial, Armor
{
    private readonly int _baseResistance;
    private readonly Resistance _resistance;
    public Material Material { get; private set; }

    public BaseJewelry(Guid id, 
                       ItemCondition condition, 
                       ItemQuality quality, 
                       float weight,
                       int baseValue,
                       BodyPart[] bodyParts,
                       Material material,
                       ItemCategory category,
                       int baseResistance) : base(id,
                                                  category,
                                                  condition, 
                                                  quality, 
                                                  weight, 
                                                  baseValue, 
                                                  bodyParts)
    {
        Material = material;
        _resistance = Rng.Bool() ? Resistance.Magical : Resistance.Phantasmal;
        _baseResistance = baseResistance;
        AlterBaseValue((int)(BaseValue * (Material.GetMaterialMultiplier() - 1f)));
    }

    public int GetResistance(Resistance resistance)
    {
        if (_resistance == resistance)
            return GetAdjustedValue((int)(_baseResistance * Material.GetMaterialMultiplier()));
        return 0;
    }
}