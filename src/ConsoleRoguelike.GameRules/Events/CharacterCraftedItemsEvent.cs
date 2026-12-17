using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Events;

public record CharacterCraftedItemsEvent : Event
{
    public Character Character { get; }
    public Recipe Recipe { get; }
    public List<Item> Ingredients { get; }
    public List<Item> Products { get; }

    public CharacterCraftedItemsEvent(Character character, Recipe recipe, List<Item> ingredients, List<Item> products)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Recipe = recipe ?? throw new ArgumentNullException(nameof(recipe));
        Ingredients = ingredients ?? throw new ArgumentNullException(nameof(ingredients));
        Products = products ?? throw new ArgumentNullException(nameof(products));
    }
}
