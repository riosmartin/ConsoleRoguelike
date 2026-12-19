using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.GameRules.Gathering;

public static class GatheringRules
{
    public static double GetDepletionChance(Character gatherer)
        => 0.5 * Math.Pow(0.5, Math.Max(0, gatherer.GetStat(CharacterStat.GatheringPower)) / 100);
    public const int QualityVariation = 5;

    public static int GetConditionCost(GatheringTool tool) => tool.IsImprovisedGatheringTool ? 5 : 1;

    public static int GetQuality(GatheringTool tool, int variation)
    {
        int quality = Math.Clamp((int)Math.Round(10 + 0.65 * tool.Quality.CurrentValue + tool.GatheringMaterialBonus + variation), 1, 100);
        if (tool.IsImprovisedGatheringTool)
            return Math.Clamp((int)Math.Round(quality * 0.25), 1, 25);

        return tool.GatheringActivity == GatheringActivity.Woodcutting ? Math.Max(30, quality) : quality;
    }

    public static GatheringTool SelectTool(Humanoid gatherer, ResourceNode node, bool usableOnly = true)
    {
        return gatherer.GetItems().OfType<GatheringTool>()
                       .Where(x => x.GatheringActivity == node.GatheringActivity && (!usableOnly || x.Condition.CurrentValue >= GetConditionCost(x)))
                       .OrderBy(x => x.IsImprovisedGatheringTool)
                       .ThenByDescending(x => Enumerable.Range(-QualityVariation, 2 * QualityVariation + 1).Average(variation => GetQuality(x, variation)))
                       .ThenByDescending(x => x.Condition.CurrentValue)
                       .FirstOrDefault();
    }
}
