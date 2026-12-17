using ConsoleRoguelike.Demo.Items.Recipes;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Items;

public class RecipeItemDescriptor : Descriptor
{
    public RecipeItemDescriptor(string templateKey) : base(templateKey, typeof(BaseRecipeItem))
    {

    }

    protected override (string Name, object Value)[] GetArguments(Character character, object element)
    {
        BaseRecipeItem recipeItem = (BaseRecipeItem)element;
        return new (string, object)[] { ("recipe", GameIdentities.Instance.RecipeIdentityProvider.Get(recipeItem.Recipe).Name) };
    }
}
