namespace ConsoleRoguelike.GameRules.Items.Enchantments;

public class ItemEnchantments
{
    public List<ItemEnchantment> Enchantments { get; }

    public ItemEnchantments(List<ItemEnchantment> enchantments)
    {
        Enchantments = enchantments;
    }

    public List<ItemEnchantment> Get(Func<ItemEnchantment, bool> predicate)
    {
        return Enchantments.Where(predicate).ToList();
    }
}

