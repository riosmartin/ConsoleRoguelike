namespace ConsoleRoguelike.GameRules.Items.Enchantments;

public class InvalidEnchantmentException : Exception
{
    public InvalidEnchantmentException(ItemEnchantment enchantment, Item item) : base($"Enchantment {enchantment.GetType().Name} cannot be applied to item {item.GetType().Name}")
    {

    }
}