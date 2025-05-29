using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Armors;

public abstract class BaseHeavyArmor : BaseEquipment, MadeOfMaterial
{
    public int BasePhysicalResistance { get; private set; }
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
        BasePhysicalResistance = basePhysicalResistance;
        Material = material;
        AddCharacterMutator(new StatMutator(CharacterStat.PhysicalResistance, (int)(basePhysicalResistance * Material.GetMaterialMultiplier())));
        AlterBaseValue((int)(BaseValue * Material.GetMaterialMultiplier()));
    }
}