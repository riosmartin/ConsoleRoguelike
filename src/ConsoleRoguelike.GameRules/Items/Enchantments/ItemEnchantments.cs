using ConsoleRoguelike.Shared;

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

    public ItemEnchantment GetRandomApplicableEnchantment(Item item, ItemRarity maxRarity)
    {
        for (ItemRarity rarity = maxRarity; rarity > ItemRarity.Common; rarity--)
        {
            List<ItemEnchantment> applicableEnchantments = Get(x => x.Rarity == rarity && x.CanBeAppliedTo(item));

            if (applicableEnchantments.Count > 0)
                return applicableEnchantments.Random();
        }

        throw new NoApplicableEnchantmentException(item, maxRarity);
    }
}
