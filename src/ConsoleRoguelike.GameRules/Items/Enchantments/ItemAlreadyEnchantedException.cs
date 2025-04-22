namespace ConsoleRoguelike.GameRules.Items.Enchantments;

public class ItemAlreadyEnchantedException : Exception
{
    public ItemAlreadyEnchantedException(Item item) : base($"Item {item.GetType().Name} already has an enchantment")
    {

    }
}