using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.GameRules.Items.Enchantments;

namespace ConsoleRoguelike.Demo.Items.Enchantments;

public abstract class BaseItemEnchantment : ItemEnchantment
{
    public float ValueModifier { get; }
    public abstract ItemRarity Rarity { get; }

    protected BaseItemEnchantment(float valueModifier)
    {
        ValueModifier = valueModifier;
    }

    public void Apply(Item item)
    {
        item.AlterBaseValue((int)(item.BaseValue * (ValueModifier - 1f)));
        InternalApply(item);
    }

    protected static float PowerMultiplier(Item item) => item switch
    {
        MadeOfMaterial metal => metal.Material.GetMaterialMultiplier(),
        MadeOfFabric fabric => fabric.Fabric.GetFabricMultiplier(),
        _ => 1f
    };

    public virtual void UpgradeLegacyEffects(Item item) { }

    protected void UpgradeStat(Item item, GameRules.Characters.CharacterStat stat, int oldPower)
    {
        var equipment = (GameRules.Characters.Equipments.Equipment)item;
        var existing = equipment.CharacterMutators.OfType<GameRules.Characters.Mutators.StatMutator>()
            .LastOrDefault(x => x.Stat == stat && x.Value == oldPower);
        if (existing != null)
        {
            equipment.RemoveCharacterMutator(existing);
            equipment.AddCharacterMutator(new GameRules.Characters.Mutators.StatMutator(stat, oldPower * PowerMultiplier(item)));
        }
    }

    protected abstract void InternalApply(Item item);

    public abstract bool CanBeAppliedTo(Item item);
    
}