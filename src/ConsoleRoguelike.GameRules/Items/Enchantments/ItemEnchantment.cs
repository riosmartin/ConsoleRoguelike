namespace ConsoleRoguelike.GameRules.Items.Enchantments;

public interface ItemEnchantment
{
    public float ValueModifier { get; }
    public ItemRarity Rarity { get; }
    public void Apply(Item item);
    public bool CanBeAppliedTo(Item item);
    public void UpgradeLegacyEffects(Item item) { }
}