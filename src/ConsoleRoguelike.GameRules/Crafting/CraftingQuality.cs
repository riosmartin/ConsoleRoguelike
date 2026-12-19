using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Crafting;

/// <summary>
/// The quality and condition of what is crafted. Nothing is random, so they can be shown before crafting.
/// </summary>
public static class CraftingQuality
{
    private const float CraftingPowerFactor = 0.25f;
    private const float QualitySkillFactor = 0.5f;
    private const float MaxBonus = 100f;
    private const int MaxQuality = 100;

    /// <summary>
    /// The percentage added to the quality of the ingredients, from 0 to 100.
    /// </summary>
    public static float GetBonus(Character crafter, Recipe recipe)
    {
        float craftingPower = crafter.GetStat(CharacterStat.CraftingPower);

        float bonus = craftingPower * CraftingPowerFactor * (1f + crafter.GetAttribute(recipe.QualityAttribute) / 100f);
        if (recipe.GetProfessionSkill() is { } profession)
            bonus += crafter.GetSkill(profession) * CraftingPowerFactor;
        if (recipe.QualitySkill is { } skill)
            bonus += crafter.GetSkill(skill) * (recipe.GetProfessionSkill() == Characters.Skills.CharacterSkill.Smithing ? 0.05f : QualitySkillFactor);

        return Math.Clamp(bonus, 0f, MaxBonus);
    }

    public static int GetQuality(Character crafter, Recipe recipe, IReadOnlyList<Item> ingredients)
    {
        double quality = GetQualityIngredients(recipe, ingredients).Average(x => x.Quality.CurrentValue) * (1d + GetBonus(crafter, recipe) / 100d);

        //Rounded before truncating, so a value that should be whole isn't lowered by float precision errors.
        return Math.Min((int)Math.Round(quality, 2), MaxQuality);
    }

    public static int GetCondition(Recipe recipe, IReadOnlyList<Item> ingredients)
    {
        return (int)GetQualityIngredients(recipe, ingredients).Average(x => x.Condition.CurrentValue);
    }

    //Containers don't count, or the flask that a potion leaves, always perfect, would improve any potion.
    private static List<Item> GetQualityIngredients(Recipe recipe, IReadOnlyList<Item> ingredients)
    {
        List<IngredientRequirement> requirements = recipe.Requirements.OfType<IngredientRequirement>().Where(x => x.AffectsQuality).ToList();

        return ingredients.Where(item => requirements.Any(x => x.Accepts(item))).ToList();
    }
}
