using ConsoleRoguelike.Application.Presentation.Identities.Crafting;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Application.Screens.Utils;

public static class CraftingPresentationUtils
{
    public static string GetIngredientName(IngredientRequirement requirement)
    {
        IngredientGroupIdentityProvider groups = GameIdentities.Instance.IngredientGroupIdentityProvider;

        return groups.IsGroup(requirement.ItemType)
            ? groups.Get(requirement.ItemType).Name
            : GameIdentities.Instance.ItemIdentityProvider.Get(requirement.ItemType).Name;
    }

    public static string GetHowToLearn(Recipe recipe)
    {
        if (!recipe.UnlockedBy.Any())
            return GameTexts.Instance.Get("ui-crafting-learn-by-reading");

        string skills = string.Join(", ", recipe.UnlockedBy.Select(x => GameTexts.Instance.Get("ui-crafting-skill-level",
                                                                                              ("skill", GameIdentities.Instance.SkillIdentityProvider.Get(x.Skill).Name),
                                                                                              ("level", x.RequiredAmount))));
        return GameTexts.Instance.Get(recipe.CanLearnFromItem ? "ui-crafting-learn-by-skill" : "ui-crafting-learn-by-skill-only", ("skills", skills));
    }
}
