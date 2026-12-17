using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items.Enchantments;
using ConsoleRoguelike.GameRules.Items.Mutators;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.GameRules.Items;

public interface Item : Entity
{
    public IList<ItemMutator> Mutators { get; }
    public int BaseValue { get; }
    public int Value { get; }
    public ItemCondition Condition { get; }
    public ItemQuality Quality { get; }
    public float Weight { get; }
    public ItemCategory Category { get; }
    public ItemRarity Rarity { get; }
    public ItemEnchantment Enchantment { get; }

    /// <summary>
    /// Who crafted it, or null.
    /// </summary>
    public string CrafterName { get; }
    public void AlterCondition(int deltaCondition, EventBag eventBag);
    public void AlterQuality(int deltaQuality, EventBag eventBag);
    public int GetThrowDistance(int throwingPower);
    public int GetThrowDamage(int throwingPower);
    public int GetThrowPrecision(int throwingPower, int distance);
    public void SetEnchantment(ItemEnchantment enchantment);
    public void SetRarity(ItemRarity rarity);
    public void AddMutator(ItemMutator mutator);
    public void RemoveMutator(ItemMutator mutator);
    public void AlterBaseValue(int deltaValue);
    public void SetCrafterName(string crafterName);
}