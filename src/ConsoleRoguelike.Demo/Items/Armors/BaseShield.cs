using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.Demo.Items.Armors;

public abstract class BaseShield : BaseEquipment, Shield, MadeOfMaterial
{
    private readonly int _physicalResistance;
    public Material Material { get; }
    public float BlockChance { get; }
    public float Absorption { get; }
    public float RangedBlockBonus { get; }

    protected BaseShield(Guid id, ItemCondition condition, ItemQuality quality, Material material,
        float weight, int value, int physicalResistance, float blockChance, float absorption, float rangedBlockBonus)
        : base(id, ItemCategory.Shield, condition, quality, weight, value, new[] { BodyPart.OffHand })
    {
        Material = material;
        float scale = material.GetMaterialMultiplier();
        _physicalResistance = physicalResistance;
        BlockChance = blockChance * scale;
        Absorption = absorption * scale;
        RangedBlockBonus = rangedBlockBonus * scale;
        AlterBaseValue((int)(BaseValue * (scale - 1f)));
    }

    public int GetResistance(Resistance resistance) => resistance == Resistance.Physical
        ? (int)(GetAdjustedValue(_physicalResistance) * Material.GetMaterialMultiplier()) : 0;

    public override void CaptureState(StateWriter writer)
    {
        base.CaptureState(writer);
        writer.Write("material", Material);
    }
}
