using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Items.Jewelries;

public abstract class BaseJewelry : BaseEquipment, MadeOfMaterial, Armor
{
    private readonly int _baseResistance;
    private Resistance _resistance;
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

    /// <summary>
    /// Replaces the resistance chosen at random when it was created, for the items that have to be the same everywhere.
    /// </summary>
    public void SetResistance(Resistance resistance)
    {
        _resistance = resistance;
    }

    public int GetResistance(Resistance resistance)
    {
        if (_resistance == resistance)
            return GetAdjustedValue((int)(_baseResistance * Material.GetMaterialMultiplier()));
        return 0;
    }

    /// <summary>
    /// The material is a constructor argument. The resistance is chosen at random when it is created, so it is restored as it was.
    /// </summary>
    public override void CaptureState(StateWriter writer)
    {
        base.CaptureState(writer);
        writer.Write("material", Material);
        writer.Write("resistance", _resistance);
    }

    public override void RestoreState(StateReader reader)
    {
        base.RestoreState(reader);
        _resistance = reader.Read<Resistance>("resistance");
    }
}
