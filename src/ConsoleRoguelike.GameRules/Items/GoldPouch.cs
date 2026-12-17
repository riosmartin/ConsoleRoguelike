using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items.Enchantments;
using ConsoleRoguelike.GameRules.Items.Mutators;
using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.GameRules.Items;

public class GoldPouch : Item, Restorable
{
    public Guid Id { get; private set; }
    public int BaseValue { get; private set; }
    public ItemCondition Condition => new ItemCondition(0);
    public ItemQuality Quality => new ItemQuality(0);
    public float Weight => 0;
    public int Value => BaseValue;
    public ItemCategory Category => ItemCategory.ValuableGold;

    public ItemRarity Rarity => throw new NotImplementedException();

    public ItemEnchantment Enchantment => throw new NotImplementedException();

    public IList<ItemMutator> Mutators => throw new NotImplementedException();

    public string CrafterName => null;

    public GoldPouch(Guid id, int amount)
    {
        Id = id;
        BaseValue = amount;
    }

    public void CaptureState(StateWriter writer)
    {
        writer.Write("amount", BaseValue);
    }

    public void RestoreState(StateReader reader)
    {
        BaseValue = reader.Read<int>("amount");
    }

    public void AlterCondition(int deltaCondition, EventBag eventBag)
    {

    }

    public void AlterQuality(int deltaCondition, EventBag eventBag)
    {

    }

    public int GetThrowDistance(int throwingPower)
    {
        throw new NotImplementedException();
    }

    public int GetThrowDamage(int throwingPower)
    {
        throw new NotImplementedException();
    }

    public int GetThrowPrecision(int throwingPower, int distance)
    {
        throw new NotImplementedException();
    }

    public void SetEnchantment(ItemEnchantment enchantment)
    {
        throw new NotImplementedException();
    }

    public void SetCrafterName(string crafterName)
    {
        throw new NotImplementedException();
    }

    public void SetRarity(ItemRarity rarity)
    {
        throw new NotImplementedException();
    }

    public void AddMutator(ItemMutator mutator)
    {
        throw new NotImplementedException();
    }

    public void RemoveMutator(ItemMutator mutator)
    {
        throw new NotImplementedException();
    }

    public void AlterBaseValue(int deltaValue)
    {
        throw new NotImplementedException();
    }
}