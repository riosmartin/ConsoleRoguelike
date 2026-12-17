using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Crafting;

/// <summary>
/// An amount of a type of item, which is used up. The requirements of a recipe don't overlap: no item fits two of them.
/// </summary>
public class IngredientRequirement : CraftingRequirement
{
    /// <summary>
    /// A concrete item, or the interface or base class of a group of them.
    /// </summary>
    public Type ItemType { get; }
    public int Amount { get; }

    /// <summary>
    /// Whether all of them have to be of one concrete type, as the ingots of a sword.
    /// </summary>
    public bool IsSameType { get; }

    /// <summary>
    /// False for containers, like the flask of a potion.
    /// </summary>
    public bool AffectsQuality { get; }

    public IngredientRequirement(Type itemType, int amount, bool isSameType = false, bool affectsQuality = true)
    {
        ItemType = itemType ?? throw new ArgumentNullException(nameof(itemType));
        if (amount < 1)
            throw new ArgumentException($"An ingredient's amount ({amount}) can't be lower than 1", nameof(amount));

        Amount = amount;
        IsSameType = isSameType;
        AffectsQuality = affectsQuality;
    }

    public bool Accepts(Item item)
    {
        return ItemType.IsInstanceOfType(item);
    }
}
