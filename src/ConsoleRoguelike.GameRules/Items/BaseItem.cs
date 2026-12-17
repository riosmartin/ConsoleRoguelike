using ConsoleRoguelike.GameRules.Characters.Conversations;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items.Enchantments;
using ConsoleRoguelike.GameRules.Items.Mutators;
using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.GameRules.Items;

public class BaseItem : Item, Restorable
{
    public delegate void QualityAlteredNotification();
    public delegate void ConditionAlteredNotification();

    public event QualityAlteredNotification OnQualityAltered;
    public event ConditionAlteredNotification OnConditionAltered;

    private readonly float _throwDamageMultiplier;
    public int BaseValue { get; private set; }
    public Guid Id { get; private set; }
    public ItemCondition Condition { get; private set; }
    public float Weight { get; private set; }
    public ItemQuality Quality { get; private set; }
    public ItemCategory Category { get; }
    public ItemEnchantment Enchantment { get; private set; }
    public ItemRarity Rarity { get; private set; }
    public string CrafterName { get; private set; }
    public IList<ItemMutator> Mutators { get; }
    public BaseItem(Guid id,
                    ItemCategory category,
                    ItemCondition condition,
                    ItemQuality quality, 
                    float weight, 
                    int baseValue,
                    float throwDamageMultiplier = 1f,
                    ItemRarity rarity = ItemRarity.Common)
    {   
        Id = id;
        Condition = condition ?? throw new ArgumentNullException(nameof(condition));
        Weight = weight;
        BaseValue = baseValue;
        Quality = quality;
        Category = category;
        _throwDamageMultiplier = throwDamageMultiplier;
        Rarity = rarity;
        Mutators = new List<ItemMutator>();
    }

    /// <summary>
    /// Condition and quality are also constructor arguments. The enchantment is captured with what it already changed
    /// (value, mutators...), so it isn't applied again.
    /// </summary>
    public virtual void CaptureState(StateWriter writer)
    {
        writer.Write("condition", Condition);
        writer.Write("quality", Quality);
        writer.Write("baseValue", BaseValue);
        writer.Write("rarity", Rarity);
        writer.Write("enchantment", Enchantment);
        writer.Write("mutators", Mutators);
        writer.Write("crafterName", CrafterName);
    }

    public virtual void RestoreState(StateReader reader)
    {
        Condition = reader.Read<ItemCondition>("condition");
        Quality = reader.Read<ItemQuality>("quality");
        BaseValue = reader.Read<int>("baseValue");
        Rarity = reader.Read<ItemRarity>("rarity");
        Enchantment = reader.Read<ItemEnchantment>("enchantment");
        CrafterName = reader.Read<string>("crafterName");
        Mutators.Clear();
        foreach (ItemMutator mutator in reader.Read<List<ItemMutator>>("mutators"))
        {
            Mutators.Add(mutator);
        }
    }

    public int Value => GetAdjustedValue(BaseValue);

    public int GetAdjustedValue(int baseValue)
    {
        return (int)(baseValue * (1f + Condition.CurrentValue / 200f + Quality.CurrentValue / 200f));
    }

    public void AlterCondition(int deltaCondition, EventBag eventBag)
    {
        Condition.AlterCurrentValue(deltaCondition);
        OnConditionAltered?.Invoke();
    }

    public void AlterQuality(int deltaQuality, EventBag eventBag)
    {
        Quality.AlterCurrentValue(deltaQuality);
        OnQualityAltered?.Invoke();
    }

    public int GetThrowDistance(int throwingPower)
    {
        return (int)Math.Round((throwingPower - Weight * 100) * 10);
    }

    public int GetThrowDamage(int throwingPower)
    {
        return (int) (5 * Weight * _throwDamageMultiplier * (throwingPower / 100f));
    }

    public int GetThrowPrecision(int throwingPower, int distance)
    {
        throw new NotImplementedException();
    }

    public void SetEnchantment(ItemEnchantment enchantment)
    {
        if (Enchantment is not null)
            throw new ItemAlreadyEnchantedException(this);
        
        if (!enchantment.CanBeAppliedTo(this))
            throw new InvalidEnchantmentException(enchantment, this);

        Enchantment = enchantment;
        enchantment.Apply(this);
        Rarity = enchantment.Rarity;
    }

    public void SetCrafterName(string crafterName)
    {
        CrafterName = crafterName;
    }

    public void SetRarity(ItemRarity rarity)
    {
        Rarity = rarity;
    }

    public void AddMutator(ItemMutator mutator)
    {
        Mutators.Add(mutator);
    }

    public void RemoveMutator(ItemMutator mutator)
    {
        Mutators.Remove(mutator);
    }

    public void AlterBaseValue(int deltaValue)
    {
        BaseValue += deltaValue;
    }
}