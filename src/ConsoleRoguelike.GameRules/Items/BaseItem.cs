using ConsoleRoguelike.GameRules.Characters.Conversations;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items.Enchantments;
using ConsoleRoguelike.GameRules.Items.Mutators;

namespace ConsoleRoguelike.GameRules.Items;

public class BaseItem : Item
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

    public int GetThrowSpCost()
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