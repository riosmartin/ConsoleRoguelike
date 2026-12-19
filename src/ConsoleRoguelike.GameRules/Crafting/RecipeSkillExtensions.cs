using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.GameRules.Crafting;

public static class RecipeSkillExtensions
{
    public static CharacterSkill? GetProfessionSkill(this Recipe recipe)
    {
        return recipe.Category switch
        {
            RecipeCategory.Alchemy => CharacterSkill.Alchemy,
            RecipeCategory.Food or RecipeCategory.Drinks => CharacterSkill.Cooking,
            RecipeCategory.Survival => CharacterSkill.Survival,
            RecipeCategory.Swords or RecipeCategory.Axes or RecipeCategory.BluntWeapons or
            RecipeCategory.Daggers or RecipeCategory.Bows or RecipeCategory.Crossbows or
            RecipeCategory.HeavyArmor or RecipeCategory.LightArmor or RecipeCategory.Jewelry or
            RecipeCategory.Ingots => CharacterSkill.Smithing,
            _ => null,
        };
    }
}