using ConsoleRoguelike.GameRules.Items.Enchantments;

namespace ConsoleRoguelike.Application.Presentation.Identities.Items;

public class ItemEnchantmentIdentityProvider
{
    private readonly Dictionary<Type, ItemEnchantmentIdentity> _identities;

    public ItemEnchantmentIdentityProvider(Dictionary<Type, ItemEnchantmentIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));
    }

    public ItemEnchantmentIdentity Get(ItemEnchantment itemEnchantment)
    {
        return _identities[itemEnchantment.GetType()];
    }
}