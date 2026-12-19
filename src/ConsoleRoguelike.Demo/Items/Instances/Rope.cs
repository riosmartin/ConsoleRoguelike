using ConsoleRoguelike.GameRules.Items;
namespace ConsoleRoguelike.Demo.Items.Instances;
public class Rope : BaseItem
{
    public Rope(Guid id, ItemCondition condition, ItemQuality quality) : base(id, ItemCategory.Misc, condition, quality, 0.8f, 12) { }
}