namespace ConsoleRoguelike.GameRules.Items.Enchantments;

public interface ItemEnchantment
{
    public ItemRarity Rarity { get; }
    public void Apply(Item item);
    public bool CanBeAppliedTo(Item item);
}