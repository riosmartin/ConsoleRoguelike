namespace ConsoleRoguelike.GameRules.Items.Enchantments;

public class NoApplicableEnchantmentException : Exception
{
    public NoApplicableEnchantmentException(Item item, ItemRarity maxRarity) : base($"No enchantment of rarity {maxRarity} or lower can be applied to item {item.GetType().Name}")
    {

    }
}
