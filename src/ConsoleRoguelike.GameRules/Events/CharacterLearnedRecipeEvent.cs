using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.GameRules.Events;

public record CharacterLearnedRecipeEvent : Event
{
    public Character Character { get; }
    public Recipe Recipe { get; }

    public CharacterLearnedRecipeEvent(Character character, Recipe recipe)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Recipe = recipe ?? throw new ArgumentNullException(nameof(recipe));
    }
}
