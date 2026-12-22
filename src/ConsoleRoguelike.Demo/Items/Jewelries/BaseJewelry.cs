using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Items.Jewelries;

public abstract class BaseJewelry : BaseEquipment, MadeOfMaterial, Armor
{
    protected override bool HasNewIntrinsicModifiers => true;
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
        AddRingAttunement();
        AlterBaseValue((int)(BaseValue * (Material.GetMaterialMultiplier() - 1f)));
    }

    /// <summary>
    /// Replaces the resistance chosen at random when it was created, for the items that have to be the same everywhere.
    /// </summary>
    public void SetResistance(Resistance resistance)
    {
        if (Category == ItemCategory.Ring)
        {
            // The two intrinsic attunement modifiers precede any enchantment modifiers.
            CharacterMutators.RemoveAt(0);
            CharacterMutators.RemoveAt(0);
        }
        _resistance = resistance;
        AddRingAttunement();
    }

    private void AddRingAttunement()
    {
        if (Category != ItemCategory.Ring)
            return;
        float power = 6 * Material.GetMaterialMultiplier();
        CharacterMutators.Insert(0, new StatMutator(_resistance == Resistance.Magical ? CharacterStat.RedSpellpower : CharacterStat.BlackSpellpower, power));
        CharacterMutators.Insert(1, new StatMutator(_resistance == Resistance.Magical ? CharacterStat.BlueSpellpower : CharacterStat.GreenSpellpower, power));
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
        if (!reader.Has("equipmentProfileVersion"))
            SetResistance(reader.Read<Resistance>("resistance"));
        base.RestoreState(reader);
        _resistance = reader.Read<Resistance>("resistance");
    }
}
